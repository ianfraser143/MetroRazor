using BlazorApp.Application.Common.v1.Interfaces;
using BlazorApp.Application.Queries.v1;
using BlazorApp.Domain.Models.v1;
using LiteBus;

namespace BlazorApp.Application.Handlers.v1
{
    public class GetAllActivityTracksQueryHandler : IQueryHandler<GetAllActivityTracksQuery, List<ActivityTracks>>
    {
        private readonly IApplicationDbContext _context;
        public GetAllActivityTracksQueryHandler(IApplicationDbContext context) => _context = context;

        public async Task<List<ActivityTracks>> HandleAsync(GetAllActivityTracksQuery query)
        {
            // Reuse the existing method on the context
            return await _context.GetActivityTracksRecordsAsync();
        }
    }
}


