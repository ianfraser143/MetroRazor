using BlazorApp.Application.Common.v1.Interfaces;
using BlazorApp.Application.Queries.v1;
using BlazorApp.Domain.Models.v1;
using LiteBus;

namespace BlazorApp.Application.Handlers.v1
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


