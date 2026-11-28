using BlazorApp.Application.Common.v1.Interfaces;
using BlazorApp.Application.Queries.v1;
using BlazorApp.Domain.Models.v1;
using LiteBus;
using MongoDB.Driver;

namespace BlazorApp.Application.Handlers.v1
{
    public class GetNoteByIdQueryHandler : IQueryHandler<GetNoteByIdQuery, Notes?>
    {
        private readonly IApplicationDbContext _context;
        public GetNoteByIdQueryHandler(IApplicationDbContext context) => _context = context;

        public async Task<Notes?> HandleAsync(GetNoteByIdQuery query)
        {
            var filter = Builders<Notes>.Filter.Eq(n => n.Id, query.Id);
            return await _context.Notes.Find(filter).FirstOrDefaultAsync();
        }
    }
}

