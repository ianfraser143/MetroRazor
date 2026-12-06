using BlazorApp.Application.Common.v2.Interfaces;
using BlazorApp.Application.Queries.v2;
using BlazorApp.Domain.Models.v2;
using LiteBus;
using MongoDB.Driver;

namespace BlazorApp.Application.Handlers.v2
{
    public class GetNFIRSByIdQueryHandler : IQueryHandler<GetNFIRSByIdQuery, NFIRS?>
    {
        private readonly IApplicationDbContext _context;
        public GetNFIRSByIdQueryHandler(IApplicationDbContext context) => _context = context;

        public async Task<NFIRS?> HandleAsync(GetNFIRSByIdQuery query)
        {
            var filter = Builders<NFIRS>.Filter.Eq(n => n.Id, query.Id);
            return await _context.NFIRS.Find(filter).FirstOrDefaultAsync();
        }
    }
}
