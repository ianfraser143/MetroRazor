using BlazorApp.Application.Common.v1.Interfaces;
using BlazorApp.Application.Queries.v1;
using BlazorApp.Domain.Models.v1;
using LiteBus;
using MongoDB.Driver;

namespace BlazorApp.Application.Handlers.v1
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

