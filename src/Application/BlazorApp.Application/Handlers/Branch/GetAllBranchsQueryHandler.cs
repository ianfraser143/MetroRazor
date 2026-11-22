using BlazorApp.Api.Queries;
using BlazorApp.Application.Common.Interfaces;
using BlazorApp.Application.Queries;
using BlazorApp.Web.Data.Models;
using LiteBus;

namespace BlazorApp.Application.Handlers
{
    public class GetAllBranchsQueryHandler : IQueryHandler<GetAllBranchsQuery, List<Branchs>>
    {
        private readonly IApplicationDbContext _context;
        public GetAllBranchsQueryHandler(IApplicationDbContext context) => _context = context;

        public async Task<List<Branchs>> HandleAsync(GetAllBranchsQuery query)
        {
            // Reuse the existing method on the context
            return await _context.GetBranchsRecordsAsync();
        }
    }
}




