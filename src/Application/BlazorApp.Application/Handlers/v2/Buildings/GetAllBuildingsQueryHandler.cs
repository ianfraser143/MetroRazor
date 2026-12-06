using BlazorApp.Application.Common.v2.Interfaces;
using BlazorApp.Application.Queries.v2;
using BlazorApp.Domain.Models.v2;
using LiteBus;

namespace BlazorApp.Application.Handlers.v2
{
    public class GetAllBuildingsQueryHandler : IQueryHandler<GetAllBuildingsQuery, List<Buildings>>
    {
        private readonly IApplicationDbContext _context;
        public GetAllBuildingsQueryHandler(IApplicationDbContext context) => _context = context;

        public async Task<List<Buildings>> HandleAsync(GetAllBuildingsQuery query)
        {
            // Reuse the existing method on the context
            return await _context.GetBuildingsRecordsAsync();
        }
    }
}
