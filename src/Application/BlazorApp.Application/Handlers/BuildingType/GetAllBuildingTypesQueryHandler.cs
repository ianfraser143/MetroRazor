using BlazorApp.Api.Queries;
using BlazorApp.Application.Common.Interfaces;
using BlazorApp.Application.Queries;
using BlazorApp.Web.Data.Models;
using LiteBus;

namespace BlazorApp.Application.Handlers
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


