using BlazorApp.Application.Common.v2.Interfaces;
using BlazorApp.Application.Queries.v2;
using BlazorApp.Domain.Models.v2;
using LiteBus;

namespace BlazorApp.Application.Handlers.v2
{
    public class GetAllAgenciesResourcesQueryHandler : IQueryHandler<GetAllAgenciesResourcesQuery, List<AgenciesResources>>
    {
        private readonly IApplicationDbContext _context;
        public GetAllAgenciesResourcesQueryHandler(IApplicationDbContext context) => _context = context;

        public async Task<List<AgenciesResources>> HandleAsync(GetAllAgenciesResourcesQuery query)
        {
            // Reuse the existing method on the context
            return await _context.GetAgenciesResourcesRecordsAsync();
        }
    }
}
