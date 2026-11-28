using BlazorApp.Application.Common.v1.Interfaces;
using BlazorApp.Application.Queries.v1;
using BlazorApp.Domain.Models.v1;
using LiteBus;

namespace BlazorApp.Application.Handlers.v1
{
    public class GetAllNimstypesQueryHandler : IQueryHandler<GetAllNimstypesQuery, List<Nimstypes>>
    {
        private readonly IApplicationDbContext _context;
        public GetAllNimstypesQueryHandler(IApplicationDbContext context) => _context = context;

        public async Task<List<Nimstypes>> HandleAsync(GetAllNimstypesQuery query)
        {
            // Reuse the existing method on the context
            return await _context.GetNimstypesRecordsAsync();
        }
    }
}



