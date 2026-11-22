using BlazorApp.Api.Queries;
using BlazorApp.Application.Common.Interfaces;
using BlazorApp.Application.Queries;
using BlazorApp.Web.Data.Models;
using LiteBus;
using MongoDB.Driver;

namespace BlazorApp.Application.Handlers
{
    public class GetSuitesByIdQueryHandler : IQueryHandler<GetSuitesByIdQuery, Suites?>
    {
        private readonly IApplicationDbContext _context;
        public GetSuitesByIdQueryHandler(IApplicationDbContext context) => _context = context;

        public async Task<Suites?> HandleAsync(GetSuitesByIdQuery query)
        {
            var filter = Builders<Suites>.Filter.Eq(n => n.Id, query.Id);
            return await _context.Suites.Find(filter).FirstOrDefaultAsync();
        }
    }
}

