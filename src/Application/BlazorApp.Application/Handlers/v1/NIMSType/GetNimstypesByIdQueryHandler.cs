using BlazorApp.Application.Common.v1.Interfaces;
using BlazorApp.Application.Queries.v1;
using BlazorApp.Domain.Models.v1;
using LiteBus;
using MongoDB.Driver;

namespace BlazorApp.Application.Handlers.v1
{
    public class GetNimstypesByIdQueryHandler : IQueryHandler<GetNimstypesByIdQuery, Nimstypes?>
    {
        private readonly IApplicationDbContext _context;
        public GetNimstypesByIdQueryHandler(IApplicationDbContext context) => _context = context;

        public async Task<Nimstypes?> HandleAsync(GetNimstypesByIdQuery query)
        {
            var filter = Builders<Nimstypes>.Filter.Eq(n => n.Id, query.Id);
            return await _context.Nimstypes.Find(filter).FirstOrDefaultAsync();
        }
    }
}


