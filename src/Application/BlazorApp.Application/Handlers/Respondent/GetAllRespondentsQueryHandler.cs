using BlazorApp.Api.Queries;
using BlazorApp.Application.Common.Interfaces;
using BlazorApp.Application.Queries;
using BlazorApp.Web.Data.Models;
using LiteBus;

namespace BlazorApp.Application.Handlers
{
    public class GetAllRespondentsQueryHandler : IQueryHandler<GetAllRespondentsQuery, List<Respondents>>
    {
        private readonly IApplicationDbContext _context;
        public GetAllRespondentsQueryHandler(IApplicationDbContext context) => _context = context;

        public async Task<List<Respondents>> HandleAsync(GetAllRespondentsQuery query)
        {
            // Reuse the existing method on the context
            return await _context.GetRespondentsRecordsAsync();
        }
    }
}


