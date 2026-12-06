using BlazorApp.Application.Common.v2.Interfaces;
using BlazorApp.Application.Queries.v2;
using BlazorApp.Domain.Models.v2;
using LiteBus;

namespace BlazorApp.Application.Handlers.v2
{
    public class GetBuildingsByIdQueryHandler : IQueryHandler<GetBuildingsByIdQuery, Buildings?>
    {
        private readonly IApplicationDbContext _context;
        public GetBuildingsByIdQueryHandler(IApplicationDbContext context) => _context = context;

        public async Task<Buildings?> HandleAsync(GetBuildingsByIdQuery query)
        {
            return await _context.GetBuildingRecordAsync(query.Id);
        }
    }
}
