using BlazorApp.Api.Queries;
using BlazorApp.Application.Common.Interfaces;
using BlazorApp.Application.Queries;
using BlazorApp.Web.Data.Models;
using LiteBus;

namespace BlazorApp.Application.Handlers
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



