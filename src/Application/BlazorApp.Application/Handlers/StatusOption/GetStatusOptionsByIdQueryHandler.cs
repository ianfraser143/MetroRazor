using BlazorApp.Api.Queries;
using BlazorApp.Application.Common.Interfaces;
using BlazorApp.Application.Queries;
using BlazorApp.Web.Data.Models;
using LiteBus;
using MongoDB.Driver;

namespace BlazorApp.Application.Handlers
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


