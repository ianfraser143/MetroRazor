using BlazorApp.Application.Common.v2.Interfaces;
using BlazorApp.Application.Queries.v2;
using BlazorApp.Domain.Models.v2;
using LiteBus;
using MongoDB.Driver;

namespace BlazorApp.Application.Handlers.v2
{
    public class GetActivitesByIdQueryHandler : IQueryHandler<GetActivitesByIdQuery, Activites?>
    {
        private readonly IApplicationDbContext _context;
        public GetActivitesByIdQueryHandler(IApplicationDbContext context) => _context = context;

        public async Task<Activites?> HandleAsync(GetActivitesByIdQuery query)
        {
            var filter = Builders<Activites>.Filter.Eq(n => n.Id, query.Id);
            return await _context.Activites.Find(filter).FirstOrDefaultAsync();
        }
    }
}
