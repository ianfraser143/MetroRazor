using BlazorApp.Application.Common.v1.Interfaces;
using BlazorApp.Application.Queries.v1;
using BlazorApp.Domain.Models.v1;
using LiteBus;

namespace BlazorApp.Application.Handlers.v1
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


