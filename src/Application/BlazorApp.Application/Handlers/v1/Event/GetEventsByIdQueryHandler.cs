using BlazorApp.Application.Common.v1.Interfaces;
using BlazorApp.Application.Queries.v1;

using BlazorApp.Domain.Models.v1;
using LiteBus;
using MongoDB.Driver;

namespace BlazorApp.Application.Handlers.v1
{
    public class GetEventsByIdQueryHandler : IQueryHandler<GetEventsByIdQuery, Events?>
    {
        private readonly IApplicationDbContext _context;
        public GetEventsByIdQueryHandler(IApplicationDbContext context) => _context = context;

        public async Task<Events?> HandleAsync(GetEventsByIdQuery query)
        {
            var filter = Builders<Events>.Filter.Eq(n => n.Id, query.Id);
            return await _context.Events.Find(filter).FirstOrDefaultAsync();
        }
    }
}

