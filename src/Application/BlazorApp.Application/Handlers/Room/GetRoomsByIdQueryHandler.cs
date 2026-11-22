using BlazorApp.Api.Queries;
using BlazorApp.Application.Common.Interfaces;
using BlazorApp.Application.Queries;
using BlazorApp.Web.Data.Models;
using LiteBus;
using MongoDB.Driver;

namespace BlazorApp.Application.Handlers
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

