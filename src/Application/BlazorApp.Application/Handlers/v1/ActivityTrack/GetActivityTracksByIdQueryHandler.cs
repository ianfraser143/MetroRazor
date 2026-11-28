using BlazorApp.Application.Common.v1.Interfaces;
using BlazorApp.Application.Queries.v1;
using BlazorApp.Domain.Models.v1;
using LiteBus;
using MongoDB.Driver;

namespace BlazorApp.Application.Handlers.v1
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

