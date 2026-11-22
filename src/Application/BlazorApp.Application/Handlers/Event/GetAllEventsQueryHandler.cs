using BlazorApp.Api.Queries;
using BlazorApp.Application.Common.Interfaces;
using BlazorApp.Application.Queries;
using BlazorApp.Web.Data.Models;
using LiteBus;

namespace BlazorApp.Application.Handlers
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


