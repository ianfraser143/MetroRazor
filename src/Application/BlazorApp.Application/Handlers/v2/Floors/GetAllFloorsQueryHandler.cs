using BlazorApp.Application.Common.v2.Interfaces;
using BlazorApp.Application.Queries.v2;
using BlazorApp.Domain.Models.v2;
using LiteBus;

namespace BlazorApp.Application.Handlers.v2
{
    public class GetAllFloorsQueryHandler : IQueryHandler<GetAllFloorsQuery, List<Floors>>
    {
        private readonly IApplicationDbContext _context;
        public GetAllFloorsQueryHandler(IApplicationDbContext context) => _context = context;

        public async Task<List<Floors>> HandleAsync(GetAllFloorsQuery query)
        {
            // Reuse the existing method on the context
            return await _context.GetFloorsRecordsAsync();
        }
    }
}
