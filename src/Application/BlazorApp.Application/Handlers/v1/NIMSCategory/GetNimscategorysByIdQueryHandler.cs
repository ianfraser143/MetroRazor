using BlazorApp.Application.Common.v1.Interfaces;
using BlazorApp.Application.Queries.v1;
using BlazorApp.Domain.Models.v1;
using LiteBus;
using MongoDB.Driver;

namespace BlazorApp.Application.Handlers.v1
{
    public class GetNimscategorysByIdQueryHandler : IQueryHandler<GetNimscategorysByIdQuery, Nimscategorys?>
    {
        private readonly IApplicationDbContext _context;
        public GetNimscategorysByIdQueryHandler(IApplicationDbContext context) => _context = context;

        public async Task<Nimscategorys?> HandleAsync(GetNimscategorysByIdQuery query)
        {
            var filter = Builders<Nimscategorys>.Filter.Eq(n => n.Id, query.Id);
            return await _context.Nimscategories.Find(filter).FirstOrDefaultAsync();
        }
    }
}




