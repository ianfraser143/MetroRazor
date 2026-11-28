using BlazorApp.Application.Common.v1.Interfaces;
using BlazorApp.Application.Queries.v1;
using BlazorApp.Domain.Models.v1;
using LiteBus;

namespace BlazorApp.Application.Handlers.v1
{
    public class GetAllNoteQueryHandler : IQueryHandler<GetAllNoteQuery, List<Notes>>
    {
        private readonly IApplicationDbContext _context;
        public GetAllNoteQueryHandler(IApplicationDbContext context) => _context = context;

        public async Task<List<Notes>> HandleAsync(GetAllNoteQuery query)
        {
            // Reuse the existing method on the context
            return await _context.GetNotesRecordsAsync();
        }
    }
}


