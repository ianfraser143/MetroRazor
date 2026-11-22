using BlazorApp.Api.Queries;
using BlazorApp.Application.Common.Interfaces;
using BlazorApp.Application.Queries;
using BlazorApp.Web.Data.Models;
using LiteBus;

namespace BlazorApp.Application.Handlers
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



