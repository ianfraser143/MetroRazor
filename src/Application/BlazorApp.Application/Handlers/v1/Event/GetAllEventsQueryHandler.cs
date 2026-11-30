using BlazorApp.Application.Common.v1.Interfaces;
using BlazorApp.Application.Queries.v1;

using BlazorApp.Domain.Models.v1;
using LiteBus;

namespace BlazorApp.Application.Handlers.v1
{
    public class GetAllEventsQueryHandler : IQueryHandler<GetAllEventsQuery, List<Events>>
    {
        private readonly IApplicationDbContext _context;
        public GetAllEventsQueryHandler(IApplicationDbContext context) => _context = context;

        public async Task<List<Events>> HandleAsync(GetAllEventsQuery query)
        {
            // Reuse the existing method on the context
            return await _context.GetEventsRecordsAsync();
        }
    }
}


