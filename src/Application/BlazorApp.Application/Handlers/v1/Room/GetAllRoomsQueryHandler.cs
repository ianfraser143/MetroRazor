using BlazorApp.Application.Common.v1.Interfaces;
using BlazorApp.Application.Queries.v1;
using BlazorApp.Domain.Models.v1;
using LiteBus;

namespace BlazorApp.Application.Handlers.v1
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


