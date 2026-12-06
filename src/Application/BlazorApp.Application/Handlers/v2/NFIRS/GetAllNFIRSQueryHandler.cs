using BlazorApp.Application.Common.v2.Interfaces;
using BlazorApp.Application.Queries.v2;
using BlazorApp.Domain.Models.v2;
using LiteBus;

namespace BlazorApp.Application.Handlers.v2
{
    public class GetAllNFIRSQueryHandler : IQueryHandler<GetAllNFIRSQuery, List<NFIRS>>
    {
        private readonly IApplicationDbContext _context;
        public GetAllNFIRSQueryHandler(IApplicationDbContext context) => _context = context;

        public async Task<List<NFIRS>> HandleAsync(GetAllNFIRSQuery query)
        {
            // Reuse the existing method on the context
            return await _context.GetNFIRSRecordsAsync();
        }
    }
}
