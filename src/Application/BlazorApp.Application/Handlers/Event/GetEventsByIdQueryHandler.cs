using BlazorApp.Api.Queries;
using BlazorApp.Application.Common.Interfaces;
using BlazorApp.Application.Queries;
using BlazorApp.Web.Data.Models;
using LiteBus;
using MongoDB.Driver;

namespace BlazorApp.Application.Handlers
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

