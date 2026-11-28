using BlazorApp.Application.Common.v1.Interfaces;
using BlazorApp.Application.Queries.v1;
using BlazorApp.Domain.Models.v1;
using LiteBus;

namespace BlazorApp.Application.Handlers.v1
{
    public class GetAllStatusOptionsQueryHandler : IQueryHandler<GetAllStatusOptionsQuery, List<StatusOptions>>
    {
        private readonly IApplicationDbContext _context;
        public GetAllStatusOptionsQueryHandler(IApplicationDbContext context) => _context = context;

        public async Task<List<StatusOptions>> HandleAsync(GetAllStatusOptionsQuery query)
        {
            // Reuse the existing method on the context
            return await _context.GetStatusOptionsRecordsAsync();
        }
    }
}



