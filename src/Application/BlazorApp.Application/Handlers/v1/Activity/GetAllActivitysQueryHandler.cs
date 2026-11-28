using BlazorApp.Application.Common.v1.Interfaces;
using BlazorApp.Application.Queries.v1;
using BlazorApp.Domain.Models.v1;
using LiteBus;

namespace BlazorApp.Application.Handlers.v1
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



