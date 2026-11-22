using BlazorApp.Api.Queries;
using BlazorApp.Application.Common.Interfaces;
using BlazorApp.Application.Queries;
using BlazorApp.Web.Data.Models;
using LiteBus;

namespace BlazorApp.Application.Handlers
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


