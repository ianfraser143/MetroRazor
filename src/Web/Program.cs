using BlazorApp.Application;
using BlazorApp.Domain.Models.v1;
using BlazorApp.Infrastructure;
using BlazorApp.Infrastructure.Services;
using BlazorApp.Web;
using BlazorApp.Web.Components;
using BlazorApp.Web.Components.Account;
using BlazorApp.Web.Data;
using BlazorApp.Web.Services;
using BlazorApp.Web.State;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using MudBlazor.Services;





var builder = WebApplication.CreateBuilder(args);




// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents(options =>
    {
        options.DetailedErrors = builder.Environment.IsDevelopment();
    });
builder.Services.AddScoped<ProtectedSessionStorage>();
builder.Services.AddScoped<NavigationContextState>();
builder.Services.AddScoped<NavigationContextService>();
builder.Services.AddScoped<BuildingSceneAssetResolver>();
builder.Services.AddMudServices();
builder.Services.AddHttpClient("BlazorApi", client =>
{
    client.BaseAddress = new Uri(builder.Configuration["ApiBaseUrl"] ?? "https://localhost:7069/");
});
builder.Services.AddScoped(sp => sp.GetRequiredService<IHttpClientFactory>().CreateClient("BlazorApi"));

builder.Services.AddCascadingAuthenticationState();
builder.Services.AddScoped<IdentityRedirectManager>();
builder.Services.AddScoped<AuthenticationStateProvider, IdentityRevalidatingAuthenticationStateProvider>();

// Clean Architecture - MongoDB & Persistence via Infrastructure
builder.Services.AddApplicationServices();
builder.Services.AddInfrastructureServices(builder.Configuration);
builder.Services.AddRealTimeDataSynchronization();

builder.Services.AddAuthentication(options =>
    {
        options.DefaultScheme = IdentityConstants.ApplicationScheme;
        options.DefaultSignInScheme = IdentityConstants.ExternalScheme;
    })
    .AddIdentityCookies();

// Identity services
builder.Services.AddIdentityCore<ApplicationUser>(options =>
    {
        options.SignIn.RequireConfirmedAccount = false; // Simplified for MongoDB migration
        options.Stores.SchemaVersion = IdentitySchemaVersions.Version3;
    })
    .AddUserStore<MongoUserStore>()
    .AddSignInManager()
    .AddDefaultTokenProviders();

builder.Services.AddSingleton<IEmailSender<ApplicationUser>, IdentityNoOpEmailSender>();

var app = builder.Build();

var seedFolder = Path.GetFullPath(
    Path.Combine(
        app.Environment.ContentRootPath,
        "..",
        "Domain",
        "BlazorApp.Domain",
        "seedJson"));

// Set to true to drop the DMS database (if it exists) and repopulate it from seedJson
bool resetAndSeedDmsDatabase = false;
if (resetAndSeedDmsDatabase)
{
    //var seedJsonPath = System.IO.Path.GetFullPath(
    //    System.IO.Path.Combine(app.Environment.ContentRootPath, "..", "Domain", "BlazorApp.Domain", "seedJson"));
    await DmsDatabaseSeeder.DropAndRepopulateAsync(app.Services, seedFolder);
}

bool prepjsonseed = false;
if (prepjsonseed)
{
    var converter = new SeedIdConverter(app.Environment);

    await converter.ProcessAsync();

    Console.WriteLine("Done.");
}


// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();
app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();
app.MapHub<DataSyncHub>("/hubs/data-sync");

// Add additional endpoints required by the Identity /Account Razor components.
app.MapAdditionalIdentityEndpoints();

app.Run();
