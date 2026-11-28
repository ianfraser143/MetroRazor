using BlazorApp.Application.Common.v1.Interfaces;
using BlazorApp.Application.Queries.v1;
using BlazorApp.Domain.Models.v1;
using LiteBus;

namespace BlazorApp.Application.Handlers.v1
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


