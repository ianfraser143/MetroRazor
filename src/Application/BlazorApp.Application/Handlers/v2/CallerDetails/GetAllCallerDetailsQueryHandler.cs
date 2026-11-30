using BlazorApp.Application.Common.v2.Interfaces;
//using BlazorApp.Application.Queries.v1;
using BlazorApp.Application.Queries.v2;
using BlazorApp.Domain.Models.v2;
using LiteBus;

namespace BlazorApp.Application.Handlers.v2
{
    public class GetAllCallerDetailsQueryHandler : IQueryHandler<GetAllCallerDetailsQuery, List<CallerDetails>>
    {
        private readonly IApplicationDbContext _context;
        public GetAllCallerDetailsQueryHandler(IApplicationDbContext context) => _context = context;

        public async Task<List<CallerDetails>> HandleAsync(GetAllCallerDetailsQuery query)
        {
            // Reuse the existing method on the context
            return await _context.GetCallerDetailsRecordsAsync();
        }
    }
}


