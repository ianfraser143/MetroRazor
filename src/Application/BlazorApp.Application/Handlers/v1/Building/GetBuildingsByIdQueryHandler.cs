using BlazorApp.Application.Common.v1.Interfaces;
using BlazorApp.Application.Queries.v1;
using BlazorApp.Domain.Models.v1;
using LiteBus;
using MongoDB.Driver;

namespace BlazorApp.Application.Handlers.v1
{
    public class GetBuildingsByIdQueryHandler : IQueryHandler<GetBuildingsByIdQuery, Buildings?>
    {
        private readonly IApplicationDbContext _context;
        public GetBuildingsByIdQueryHandler(IApplicationDbContext context) => _context = context;

        public async Task<Buildings?> HandleAsync(GetBuildingsByIdQuery query)
        {
            var filter = Builders<Buildings>.Filter.Eq(n => n.Id, query.Id);
            return await _context.Buildings.Find(filter).FirstOrDefaultAsync();
        }
    }
}

