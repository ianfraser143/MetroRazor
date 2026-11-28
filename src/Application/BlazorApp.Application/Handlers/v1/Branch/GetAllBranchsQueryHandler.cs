using BlazorApp.Application.Common.v1.Interfaces;
using BlazorApp.Application.Queries.v1;
using BlazorApp.Domain.Models.v1;
using LiteBus;

namespace BlazorApp.Application.Handlers.v1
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




