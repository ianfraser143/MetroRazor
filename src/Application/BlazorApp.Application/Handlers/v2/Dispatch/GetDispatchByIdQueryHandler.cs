using BlazorApp.Application.Common.v2.Interfaces;
using BlazorApp.Application.Queries.v2;
using BlazorApp.Domain.Models.v2;
using LiteBus;
using MongoDB.Driver;

namespace BlazorApp.Application.Handlers.v2
{
    public class GetDispatchByIdQueryHandler : IQueryHandler<GetDispatchByIdQuery, Dispatch?>
    {
        private readonly IApplicationDbContext _context;
        public GetDispatchByIdQueryHandler(IApplicationDbContext context) => _context = context;

        public async Task<Dispatch?> HandleAsync(GetDispatchByIdQuery query)
        {
            var filter = Builders<Dispatch>.Filter.Eq(n => n.Id, query.Id);
            return await _context.Dispatch.Find(filter).FirstOrDefaultAsync();
        }
    }
}
