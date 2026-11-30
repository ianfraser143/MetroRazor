#nullable enable
using BlazorApp.Application.Common.v1.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Driver;

namespace BlazorApp.Web.Data
{
    public partial class ApplicationDbContext : BlazorApp.Application.Common.v1.Interfaces.IApplicationDbContext, BlazorApp.Application.Common.v2.Interfaces.IApplicationDbContext
    {
        private readonly IMongoDatabase _database;
        private readonly IMongoDatabase _dmsDatabase;

        public ApplicationDbContext(
            IMongoDatabase database,
            [FromKeyedServices("DMS")] IMongoDatabase dmsDatabase)
        {
            _database = database;
            _dmsDatabase = dmsDatabase;
        }
    }
}
