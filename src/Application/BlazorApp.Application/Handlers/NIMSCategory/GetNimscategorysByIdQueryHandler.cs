using BlazorApp.Api.Queries;
using BlazorApp.Application.Common.Interfaces;
using BlazorApp.Application.Queries;
using BlazorApp.Web.Data.Models;
using LiteBus;
using MongoDB.Driver;

namespace BlazorApp.Application.Handlers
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




