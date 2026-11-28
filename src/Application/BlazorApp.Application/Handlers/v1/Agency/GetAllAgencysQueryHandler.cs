using BlazorApp.Application.Common.v1.Interfaces;
using BlazorApp.Application.Queries.v1;
using BlazorApp.Domain.Models.v1;
using LiteBus;

namespace BlazorApp.Application.Handlers.v1
{
    public class GetAllAgencysQueryHandler : IQueryHandler<GetAllAgencysQuery, List<Agencys>>
    {
        private readonly IApplicationDbContext _context;
        public GetAllAgencysQueryHandler(IApplicationDbContext context) => _context = context;

        public async Task<List<Agencys>> HandleAsync(GetAllAgencysQuery query)
        {
            // Reuse the existing method on the context
            return await _context.GetAgencysRecordsAsync();
        }
    }
}



