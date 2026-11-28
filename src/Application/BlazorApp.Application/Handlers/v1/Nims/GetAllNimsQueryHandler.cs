using BlazorApp.Application.Common.v1.Interfaces;
using BlazorApp.Application.Queries.v1;
using BlazorApp.Domain.Models.v1;
using LiteBus;

namespace BlazorApp.Application.Handlers.v1
{
    public class GetAllNimsQueryHandler : IQueryHandler<GetAllNimsQuery, List<Nims>>
    {
        private readonly IApplicationDbContext _context;
        public GetAllNimsQueryHandler(IApplicationDbContext context) => _context = context;

        public async Task<List<Nims>> HandleAsync(GetAllNimsQuery query)
        {
            // Reuse the existing method on the context
            return await _context.GetNimsRecordsAsync();
        }
    }
}


