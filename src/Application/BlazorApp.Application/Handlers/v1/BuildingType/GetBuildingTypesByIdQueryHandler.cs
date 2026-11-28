using BlazorApp.Application.Common.v1.Interfaces;
using BlazorApp.Application.Queries.v1;
using BlazorApp.Domain.Models.v1;
using LiteBus;
using MongoDB.Driver;

namespace BlazorApp.Application.Handlers.v1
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

