using BlazorApp.Api.Queries;
using BlazorApp.Application.Common.Interfaces;
using BlazorApp.Application.Queries;
using BlazorApp.Web.Data.Models;
using LiteBus;
using MongoDB.Driver;

namespace BlazorApp.Application.Handlers
{
    public class GetAgencysByIdQueryHandler : IQueryHandler<GetAgencysByIdQuery, Agencys?>
    {
        private readonly IApplicationDbContext _context;
        public GetAgencysByIdQueryHandler(IApplicationDbContext context) => _context = context;

        public async Task<Agencys?> HandleAsync(GetAgencysByIdQuery query)
        {
            var filter = Builders<Agencys>.Filter.Eq(n => n.Id, query.Id);
            return await _context.Agencies.Find(filter).FirstOrDefaultAsync();
        }
    }
}


