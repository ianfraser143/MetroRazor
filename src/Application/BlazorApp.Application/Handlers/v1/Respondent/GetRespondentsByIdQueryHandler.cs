using BlazorApp.Application.Common.v1.Interfaces;
using BlazorApp.Application.Queries.v1;
using BlazorApp.Domain.Models.v1;
using LiteBus;
using MongoDB.Driver;

namespace BlazorApp.Application.Handlers.v1
{
    public class GetRespondentsByIdQueryHandler : IQueryHandler<GetRespondentsByIdQuery, Respondents?>
    {
        private readonly IApplicationDbContext _context;
        public GetRespondentsByIdQueryHandler(IApplicationDbContext context) => _context = context;

        public async Task<Respondents?> HandleAsync(GetRespondentsByIdQuery query)
        {
            var filter = Builders<Respondents>.Filter.Eq(n => n.Id, query.Id);
            return await _context.Respondents.Find(filter).FirstOrDefaultAsync();
        }
    }
}

