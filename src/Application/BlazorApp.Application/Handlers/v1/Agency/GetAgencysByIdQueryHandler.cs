using BlazorApp.Application.Common.v1.Interfaces;
using BlazorApp.Application.Queries.v1;
using BlazorApp.Domain.Models.v1;
using LiteBus;
using MongoDB.Driver;

namespace BlazorApp.Application.Handlers.v1
{
    public class GetAgencysByIdQueryHandler : IQueryHandler<GetAgencysByIdQuery, Agencys?>
    {
        private readonly IApplicationDbContext _context;
        public GetAgencysByIdQueryHandler(IApplicationDbContext context) => _context = context;

        public async Task<Agencys?> HandleAsync(GetAgencysByIdQuery query)
        {
            var filter = Builders<Agencys>.Filter.Eq(n => n.Id, query.Id);
            return await _context.Agencys.Find(filter).FirstOrDefaultAsync();
        }
    }
}


