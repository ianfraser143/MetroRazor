using BlazorApp.Api.Queries;
using BlazorApp.Application.Common.Interfaces;
using BlazorApp.Application.Queries;
using BlazorApp.Web.Data.Models;
using LiteBus;
using MongoDB.Driver;

namespace BlazorApp.Application.Handlers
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


