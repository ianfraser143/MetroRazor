using BlazorApp.Application.Common.v2.Interfaces;
using BlazorApp.Application.Queries.v2;
using BlazorApp.Domain.Models.v2;
using LiteBus;

namespace BlazorApp.Application.Handlers.v2
{
    public class GetAllRoomsQueryHandler : IQueryHandler<GetAllRoomsQuery, List<Rooms>>
    {
        private readonly IApplicationDbContext _context;
        public GetAllRoomsQueryHandler(IApplicationDbContext context) => _context = context;

        public async Task<List<Rooms>> HandleAsync(GetAllRoomsQuery query)
        {
            // Reuse the existing method on the context
            return await _context.GetRoomsRecordsAsync();
        }
    }
}
