using BlazorApp.Api.Queries;
using BlazorApp.Application.Common.Interfaces;
using BlazorApp.Application.Queries;
using BlazorApp.Web.Data.Models;
using LiteBus;
using MongoDB.Driver;

namespace BlazorApp.Application.Handlers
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

