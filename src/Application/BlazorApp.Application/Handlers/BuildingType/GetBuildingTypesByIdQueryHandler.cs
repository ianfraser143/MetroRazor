using BlazorApp.Api.Queries;
using BlazorApp.Application.Common.Interfaces;
using BlazorApp.Application.Queries;
using BlazorApp.Web.Data.Models;
using LiteBus;
using MongoDB.Driver;

namespace BlazorApp.Application.Handlers
{
    public class GetBuildingTypesByIdQueryHandler : IQueryHandler<GetBuildingTypesByIdQuery, BuildingTypes?>
    {
        private readonly IApplicationDbContext _context;
        public GetBuildingTypesByIdQueryHandler(IApplicationDbContext context) => _context = context;

        public async Task<BuildingTypes?> HandleAsync(GetBuildingTypesByIdQuery query)
        {
            var filter = Builders<BuildingTypes>.Filter.Eq(n => n.Id, query.Id);
            return await _context.BuildingTypes.Find(filter).FirstOrDefaultAsync();
        }
    }
}

