using BlazorApp.Application.Common.v1.Interfaces;
using BlazorApp.Application.Queries.v1;
using BlazorApp.Domain.Models.v1;
using LiteBus;
using MongoDB.Driver;

namespace BlazorApp.Application.Handlers.v1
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

