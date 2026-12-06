using BlazorApp.Application.Common.v2.Interfaces;
using BlazorApp.Application.Queries.v2;
using BlazorApp.Domain.Models.v2;
using LiteBus;
using MongoDB.Driver;

namespace BlazorApp.Application.Handlers.v2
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
