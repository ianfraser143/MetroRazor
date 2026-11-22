using BlazorApp.Api.Queries;
using BlazorApp.Application.Common.Interfaces;
using BlazorApp.Application.Queries;
using BlazorApp.Web.Data.Models;
using LiteBus;
using MongoDB.Driver;

namespace BlazorApp.Application.Handlers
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



