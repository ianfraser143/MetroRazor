using BlazorApp.Application.Common.v2.Interfaces;
using BlazorApp.Application.Queries.v2;
using BlazorApp.Domain.Models.v2;
using LiteBus;

namespace BlazorApp.Application.Handlers.v2
{
    public class GetAllActivitesQueryHandler : IQueryHandler<GetAllActivitesQuery, List<Activites>>
    {
        private readonly IApplicationDbContext _context;
        public GetAllActivitesQueryHandler(IApplicationDbContext context) => _context = context;

        public async Task<List<Activites>> HandleAsync(GetAllActivitesQuery query)
        {
            // Reuse the existing method on the context
            var activites = await _context.GetActivitesRecordsAsync();
            return await _context.GetActivitesRecordsAsync();
        }
    }
}
