using BlazorApp.Web.Data;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Bson.Serialization.Conventions;
using MongoDB.Driver;

namespace BlazorApp.Infrastructure
{
    public static class DependencyInjection
    {
        private static readonly object ConventionLock = new();
        private static bool _mongoConventionsRegistered;

        public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
        {
            RegisterMongoConventions();

            var connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
            var databaseName = configuration["MongoDB:DatabaseName"] ?? "Incidents";

            var dmsConnectionString = configuration.GetConnectionString("DMSConnection")
                ?? throw new InvalidOperationException("Connection string 'DMSConnection' not found.");
            var dmsDatabaseName = MongoUrl.Create(dmsConnectionString).DatabaseName ?? "DMS";

            services.AddSingleton<IMongoClient>(_ => new MongoClient(connectionString));
            services.AddSingleton<IMongoDatabase>(sp =>
                sp.GetRequiredService<IMongoClient>().GetDatabase(databaseName));

            services.AddKeyedSingleton<IMongoClient>("DMS", (_, _) => new MongoClient(dmsConnectionString));
            services.AddKeyedSingleton<IMongoDatabase>("DMS", (sp, _) =>
                sp.GetRequiredKeyedService<IMongoClient>("DMS").GetDatabase(dmsDatabaseName));

            services.AddScoped<ApplicationDbContext>();
            services.AddScoped<BlazorApp.Application.Common.v1.Interfaces.IApplicationDbContext>(sp => sp.GetRequiredService<ApplicationDbContext>());



            services.AddScoped<BlazorApp.Application.Common.v2.Interfaces.IApplicationDbContext>(sp => sp.GetRequiredService<ApplicationDbContext>());
            services.AddScoped<BlazorApp.Application.Common.v2.Interfaces.IDMSRepository, DMSRepository>();
            services.AddScoped<BlazorApp.Application.Common.v2.Interfaces.ILiveSceneRepository, LiveSceneRepository>();
            services.AddScoped<BlazorApp.Application.Common.v2.Interfaces.Services.IAppAccountAuthenticator, AppAccountAuthenticator>();

            return services;
        }

        private static void RegisterMongoConventions()
        {
            lock (ConventionLock)
            {
                if (_mongoConventionsRegistered)
                    return;

                var conventions = new ConventionPack
                {
                    new IgnoreExtraElementsConvention(true)
                };
                ConventionRegistry.Register("BlazorApp.IgnoreExtraElements", conventions, _ => true);
                _mongoConventionsRegistered = true;
            }
        }
    }
}

