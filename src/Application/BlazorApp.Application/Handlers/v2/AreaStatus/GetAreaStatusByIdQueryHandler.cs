using BlazorApp.Application.Common.v2.Interfaces;
using BlazorApp.Application.Queries.v2;
using BlazorApp.Domain.Models.v2;
using LiteBus;
using MongoDB.Driver;

namespace BlazorApp.Application.Handlers.v2
{
    public class GetAreaStatusByIdQueryHandler : IQueryHandler<GetAreaStatusByIdQuery, AreaStatus?>
    {
        private readonly IApplicationDbContext _context;
        public GetAreaStatusByIdQueryHandler(IApplicationDbContext context) => _context = context;

        public async Task<AreaStatus?> HandleAsync(GetAreaStatusByIdQuery query)
        {
            var filter = Builders<AreaStatus>.Filter.Eq(n => n.Id, query.Id);
            return await _context.AreaStatus.Find(filter).FirstOrDefaultAsync();
        }
    }
}
