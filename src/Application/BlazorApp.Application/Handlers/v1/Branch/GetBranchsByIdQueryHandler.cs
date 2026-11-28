using BlazorApp.Application.Common.v1.Interfaces;
using BlazorApp.Application.Queries.v1;
using BlazorApp.Domain.Models.v1;
using LiteBus;
using MongoDB.Driver;

namespace BlazorApp.Application.Handlers.v1
{
    public class GetBranchsByIdQueryHandler : IQueryHandler<GetBranchsByIdQuery, Branchs?>
    {
        private readonly IApplicationDbContext _context;
        public GetBranchsByIdQueryHandler(IApplicationDbContext context) => _context = context;

        public async Task<Branchs?> HandleAsync(GetBranchsByIdQuery query)
        {
            var filter = Builders<Branchs>.Filter.Eq(n => n.Id, query.Id);
            return await _context.Branches.Find(filter).FirstOrDefaultAsync();
        }
    }
}



