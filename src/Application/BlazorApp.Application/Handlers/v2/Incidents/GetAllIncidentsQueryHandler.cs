using BlazorApp.Application.Common.v2.Interfaces;
using BlazorApp.Application.Queries.v2;
using BlazorApp.Domain.Models.v2;
using LiteBus;

namespace BlazorApp.Application.Handlers.v2
{
    public class GetAllIncidentsQueryHandler : IQueryHandler<GetAllIncidentsQuery, List<Incidents>>
    {
        private readonly IApplicationDbContext _context;
        public GetAllIncidentsQueryHandler(IApplicationDbContext context) => _context = context;

        public async Task<List<Incidents>> HandleAsync(GetAllIncidentsQuery query)
        {
            // Reuse the existing method on the context
            return await _context.GetIncidentsRecordsAsync();
        }
    }
}
