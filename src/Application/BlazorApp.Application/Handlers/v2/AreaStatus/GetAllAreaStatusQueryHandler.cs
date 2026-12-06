using BlazorApp.Application.Common.v2.Interfaces;
using BlazorApp.Application.Queries.v2;
using BlazorApp.Domain.Models.v2;
using LiteBus;

namespace BlazorApp.Application.Handlers.v2
{
    public class GetAllAreaStatusQueryHandler : IQueryHandler<GetAllAreaStatusQuery, List<AreaStatus>>
    {
        private readonly IApplicationDbContext _context;
        public GetAllAreaStatusQueryHandler(IApplicationDbContext context) => _context = context;

        public async Task<List<AreaStatus>> HandleAsync(GetAllAreaStatusQuery query)
        {
            // Reuse the existing method on the context
            return await _context.GetAreaStatusRecordsAsync();
        }
    }
}
