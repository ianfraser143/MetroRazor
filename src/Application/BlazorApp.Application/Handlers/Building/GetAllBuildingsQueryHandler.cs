using BlazorApp.Api.Queries;
using BlazorApp.Application.Common.Interfaces;
using BlazorApp.Application.Queries;
using BlazorApp.Web.Data.Models;
using LiteBus;

namespace BlazorApp.Application.Handlers
{
    public class GetAllBuildingsQueryHandler : IQueryHandler<GetAllBuildingsQuery, List<Buildings>>
    {
        private readonly IApplicationDbContext _context;
        public GetAllBuildingsQueryHandler(IApplicationDbContext context) => _context = context;

        public async Task<List<Buildings>> HandleAsync(GetAllBuildingsQuery query)
        {
            // Reuse the existing method on the context
            return await _context.GetBuildingsRecordsAsync();
        }
    }
}


