using BlazorApp.Api.Queries;
using BlazorApp.Application.Common.Interfaces;
using BlazorApp.Application.Queries;
using BlazorApp.Web.Data.Models;
using LiteBus;
using MongoDB.Driver;

namespace BlazorApp.Application.Handlers
{
    public class GetActivityTracksByIdQueryHandler : IQueryHandler<GetActivityTracksByIdQuery, ActivityTracks?>
    {
        private readonly IApplicationDbContext _context;
        public GetActivityTracksByIdQueryHandler(IApplicationDbContext context) => _context = context;

        public async Task<ActivityTracks?> HandleAsync(GetActivityTracksByIdQuery query)
        {
            var filter = Builders<ActivityTracks>.Filter.Eq(n => n.Id, query.Id);
            return await _context.ActivityTracks.Find(filter).FirstOrDefaultAsync();
        }
    }
}

