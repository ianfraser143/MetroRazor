using BlazorApp.Api.Queries;
using BlazorApp.Application.Common.Interfaces;
using BlazorApp.Application.Queries;
using BlazorApp.Web.Data.Models;
using LiteBus;

namespace BlazorApp.Application.Handlers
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


