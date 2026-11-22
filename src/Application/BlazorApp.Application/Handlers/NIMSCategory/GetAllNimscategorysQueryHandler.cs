using BlazorApp.Api.Queries;
using BlazorApp.Application.Common.Interfaces;
using BlazorApp.Application.Queries;
using BlazorApp.Web.Data.Models;
using LiteBus;

namespace BlazorApp.Application.Handlers
{
    public class GetAllNimscategorysQueryHandler : IQueryHandler<GetAllNimscategorysQuery, List<Nimscategorys>>
    {
        private readonly IApplicationDbContext _context;
        public GetAllNimscategorysQueryHandler(IApplicationDbContext context) => _context = context;

        public async Task<List<Nimscategorys>> HandleAsync(GetAllNimscategorysQuery query)
        {
            // Reuse the existing method on the context
            return await _context.GetNimscategorysRecordsAsync();
        }
    }
}





