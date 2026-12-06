// Program.cs - sets up services and request pipeline for BlazorApp.Api
using BlazorApp.Application;
using BlazorApp.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Add framework services
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new Microsoft.OpenApi.OpenApiInfo { Title = "BlazorApp.Api", Version = "v1" });
    options.SwaggerDoc("v2", new Microsoft.OpenApi.OpenApiInfo { Title = "BlazorApp.Api", Version = "v2" });
    options.DocInclusionPredicate((docName, apiDesc) =>
        string.Equals(apiDesc.GroupName, docName, StringComparison.OrdinalIgnoreCase));
});

// Clean Architecture services
builder.Services.AddApplicationServices();
builder.Services.AddInfrastructureServices(builder.Configuration);

// Allow the Blazor Web frontend to call this API
builder.Services.AddCors(options =>
{
    options.AddPolicy("BlazorWebPolicy", policy =>
        policy.WithOrigins("https://localhost:7016", "http://localhost:5065")
              .AllowAnyHeader()
              .AllowAnyMethod());
});

// Registers the 'apiVersion' route constraint automatically
builder.Services.AddApiVersioning(options =>
{
    options.DefaultApiVersion = new Asp.Versioning.ApiVersion(1, 0);
    options.AssumeDefaultVersionWhenUnspecified = true;
    options.ReportApiVersions = true;
})

.AddApiExplorer(options =>
 {
     // Formats the version as "'v'major[.minor][-status]" (e.g., v1, v2)
     options.GroupNameFormat = "'v'VVV";

     // Crucial: Replaces {version} in the route template with the actual version
     options.SubstituteApiVersionInUrl = true;
 });

var app = builder.Build();

// Always enable Swagger (restrict to Dev only before going to production)
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "BlazorApp.Api v1");
    c.SwaggerEndpoint("/swagger/v2/swagger.json", "BlazorApp.Api v2");
});

if (app.Environment.IsDevelopment())
{
    // Dev-only middleware can go here
}

app.UseHttpsRedirection();
app.UseCors("BlazorWebPolicy");
app.UseAuthorization();
app.MapControllers();

app.Run();
