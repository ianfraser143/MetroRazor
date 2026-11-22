using BlazorApp.Api.Queries;
using BlazorApp.Application.Common.Interfaces;
using BlazorApp.Application.Queries;
using BlazorApp.Web.Data.Models;
using LiteBus;
using MongoDB.Driver;

namespace BlazorApp.Application.Handlers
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

