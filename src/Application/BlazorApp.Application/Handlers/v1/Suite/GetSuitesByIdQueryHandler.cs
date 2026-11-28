using BlazorApp.Application.Common.v1.Interfaces;
using BlazorApp.Application.Queries.v1;
using BlazorApp.Domain.Models.v1;
using LiteBus;
using MongoDB.Driver;

namespace BlazorApp.Application.Handlers.v1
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

