using BlazorApp.Application.Common.v2.Interfaces;
using BlazorApp.Application.Queries.v2;
using BlazorApp.Domain.Models.v2;
using LiteBus;

namespace BlazorApp.Application.Handlers.v2
{
    public class GetAllStatusTrackerQueryHandler : IQueryHandler<GetAllStatusTrackerQuery, List<StatusTracker>>
    {
        private readonly IApplicationDbContext _context;
        public GetAllStatusTrackerQueryHandler(IApplicationDbContext context) => _context = context;

        public async Task<List<StatusTracker>> HandleAsync(GetAllStatusTrackerQuery query)
        {
            // Reuse the existing method on the context
            return await _context.GetStatusTrackerRecordsAsync();
        }
    }
}
