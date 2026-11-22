using BlazorApp.Api.Queries;
using BlazorApp.Application.Common.Interfaces;
using BlazorApp.Application.Queries;
using BlazorApp.Web.Data.Models;
using LiteBus;

namespace BlazorApp.Application.Handlers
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


