using BlazorApp.Application.Common.v1.Interfaces;
using BlazorApp.Application.Queries.v1;
using BlazorApp.Domain.Models.v1;
using LiteBus;
using MongoDB.Driver;

namespace BlazorApp.Application.Handlers.v1
{
    public class GetStatusOptionsByIdQueryHandler : IQueryHandler<GetStatusOptionsByIdQuery, StatusOptions?>
    {
        private readonly IApplicationDbContext _context;
        public GetStatusOptionsByIdQueryHandler(IApplicationDbContext context) => _context = context;

        public async Task<StatusOptions?> HandleAsync(GetStatusOptionsByIdQuery query)
        {
            var filter = Builders<StatusOptions>.Filter.Eq(n => n.Id, query.Id);
            return await _context.StatusOptions.Find(filter).FirstOrDefaultAsync();
        }
    }
}


