using BlazorApp.Api.Queries;
using BlazorApp.Application.Common.Interfaces;
using BlazorApp.Application.Queries;
using BlazorApp.Web.Data.Models;
using LiteBus;

namespace BlazorApp.Application.Handlers
{
    public class GetAllActivitysQueryHandler : IQueryHandler<GetAllActivitysQuery, List<Activitys>>
    {
        private readonly IApplicationDbContext _context;
        public GetAllActivitysQueryHandler(IApplicationDbContext context) => _context = context;

        public async Task<List<Activitys>> HandleAsync(GetAllActivitysQuery query)
        {
            // Reuse the existing method on the context
            return await _context.GetActivityRecordsAsync();
        }
    }
}



