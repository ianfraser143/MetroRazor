using BlazorApp.Application.Common.v1.Interfaces;
using BlazorApp.Application.Queries.v1;
using BlazorApp.Domain.Models.v1;
using LiteBus;
using MongoDB.Driver;

namespace BlazorApp.Application.Handlers.v1
{
    public class GetNimsByIdQueryHandler : IQueryHandler<GetNimsByIdQuery, Nims?>
    {
        private readonly IApplicationDbContext _context;
        public GetNimsByIdQueryHandler(IApplicationDbContext context) => _context = context;

        public async Task<Nims?> HandleAsync(GetNimsByIdQuery query)
        {
            var filter = Builders<Nims>.Filter.Eq(n => n.Id, query.Id);
            return await _context.Nims.Find(filter).FirstOrDefaultAsync();
        }
    }
}

