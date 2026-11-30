using BlazorApp.Application.Common.v2.Interfaces;
using BlazorApp.Application.Queries.v2;
using BlazorApp.Domain.Models.v2;
using LiteBus;
using MongoDB.Driver;

namespace BlazorApp.Application.Handlers.v2
{
    public class GetCallerDetailsByIdQueryHandler : IQueryHandler<GetCallerDetailsByIdQuery, CallerDetails?>
    {
        private readonly IApplicationDbContext _context;
        public GetCallerDetailsByIdQueryHandler(IApplicationDbContext context) => _context = context;

        public async Task<CallerDetails?> HandleAsync(GetCallerDetailsByIdQuery query)
        {
            var filter = Builders<CallerDetails>.Filter.Eq(n => n.Id, query.Id);
            return await _context.CallerDetails.Find(filter).FirstOrDefaultAsync();
        }
    }
}

