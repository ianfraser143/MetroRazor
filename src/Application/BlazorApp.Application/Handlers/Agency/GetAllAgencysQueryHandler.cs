using BlazorApp.Api.Queries;
using BlazorApp.Application.Common.Interfaces;
using BlazorApp.Application.Queries;
using BlazorApp.Web.Data.Models;
using LiteBus;

namespace BlazorApp.Application.Handlers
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



