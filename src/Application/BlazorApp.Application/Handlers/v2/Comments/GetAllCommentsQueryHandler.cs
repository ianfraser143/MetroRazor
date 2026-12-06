using BlazorApp.Application.Common.v2.Interfaces;
using BlazorApp.Application.Queries.v2;
using BlazorApp.Domain.Models.v2;
using LiteBus;

namespace BlazorApp.Application.Handlers.v2
{
    public class GetAllCommentsQueryHandler : IQueryHandler<GetAllCommentsQuery, List<Comments>>
    {
        private readonly IApplicationDbContext _context;
        public GetAllCommentsQueryHandler(IApplicationDbContext context) => _context = context;

        public async Task<List<Comments>> HandleAsync(GetAllCommentsQuery query)
        {
            // Reuse the existing method on the context
            return await _context.GetCommentsRecordsAsync();
        }
    }
}
