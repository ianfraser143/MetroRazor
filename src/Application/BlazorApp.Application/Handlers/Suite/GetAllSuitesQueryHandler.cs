using BlazorApp.Api.Queries;
using BlazorApp.Application.Common.Interfaces;
using BlazorApp.Application.Queries;
using BlazorApp.Web.Data.Models;
using LiteBus;

namespace BlazorApp.Application.Handlers
{
    public class GetAllSuitesQueryHandler : IQueryHandler<GetAllSuitesQuery, List<Suites>>
    {
        private readonly IApplicationDbContext _context;
        public GetAllSuitesQueryHandler(IApplicationDbContext context) => _context = context;

        public async Task<List<Suites>> HandleAsync(GetAllSuitesQuery query)
        {
            // Reuse the existing method on the context
            return await _context.GetSuitesRecordsAsync();
        }
    }
}


