using BlazorApp.Api.Queries;
using BlazorApp.Application.Common.Interfaces;
using BlazorApp.Application.Queries;
using BlazorApp.Web.Data.Models;
using LiteBus;
using MongoDB.Driver;

namespace BlazorApp.Application.Handlers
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

