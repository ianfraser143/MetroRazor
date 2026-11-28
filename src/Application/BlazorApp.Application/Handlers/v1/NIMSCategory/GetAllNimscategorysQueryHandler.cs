using BlazorApp.Application.Common.v1.Interfaces;
using BlazorApp.Application.Queries.v1;
using BlazorApp.Domain.Models.v1;
using LiteBus;

namespace BlazorApp.Application.Handlers.v1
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





