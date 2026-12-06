using BlazorApp.Application.Common.v2.Interfaces;
using BlazorApp.Application.Queries.v2;
using BlazorApp.Domain.Models.v2;
using LiteBus;

namespace BlazorApp.Application.Handlers.v2
{
    public class GetAllBuildingTypesQueryHandler : IQueryHandler<GetAllBuildingTypesQuery, List<BuildingTypes>>
    {
        private readonly IApplicationDbContext _context;
        public GetAllBuildingTypesQueryHandler(IApplicationDbContext context) => _context = context;

        public async Task<List<BuildingTypes>> HandleAsync(GetAllBuildingTypesQuery query)
        {
            // Reuse the existing method on the context
            return await _context.GetBuildingTypesRecordsAsync();
        }
    }
}
