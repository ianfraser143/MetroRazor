using BlazorApp.Application.Common.v2.Interfaces;
using BlazorApp.Application.Queries.v2;
using BlazorApp.Domain.Models.v2;
using LiteBus;
using MongoDB.Driver;

namespace BlazorApp.Application.Handlers.v2
{
    public class GetFloorsByIdQueryHandler : IQueryHandler<GetFloorsByIdQuery, Floors?>
    {
        private readonly IApplicationDbContext _context;
        public GetFloorsByIdQueryHandler(IApplicationDbContext context) => _context = context;

        public async Task<Floors?> HandleAsync(GetFloorsByIdQuery query)
        {
            var filter = Builders<Floors>.Filter.Eq(n => n.Id, query.Id);
            return await _context.Floors.Find(filter).FirstOrDefaultAsync();
        }
    }
}
