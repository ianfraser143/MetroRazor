using BlazorApp.Application.Common.v2.Interfaces;
using BlazorApp.Application.Queries.v2;
using BlazorApp.Domain.Models.v2;
using LiteBus;
using MongoDB.Driver;

namespace BlazorApp.Application.Handlers.v2
{
    public class GetRoomsByIdQueryHandler : IQueryHandler<GetRoomsByIdQuery, Rooms?>
    {
        private readonly IApplicationDbContext _context;
        public GetRoomsByIdQueryHandler(IApplicationDbContext context) => _context = context;

        public async Task<Rooms?> HandleAsync(GetRoomsByIdQuery query)
        {
            var filter = Builders<Rooms>.Filter.Eq(n => n.Id, query.Id);
            return await _context.Rooms.Find(filter).FirstOrDefaultAsync();
        }
    }
}
