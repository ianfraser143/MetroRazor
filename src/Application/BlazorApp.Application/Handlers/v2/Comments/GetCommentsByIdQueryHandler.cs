using BlazorApp.Application.Common.v2.Interfaces;
using BlazorApp.Application.Queries.v2;
using BlazorApp.Domain.Models.v2;
using LiteBus;
using MongoDB.Driver;

namespace BlazorApp.Application.Handlers.v2
{
    public class GetCommentsByIdQueryHandler : IQueryHandler<GetCommentsByIdQuery, Comments?>
    {
        private readonly IApplicationDbContext _context;
        public GetCommentsByIdQueryHandler(IApplicationDbContext context) => _context = context;

        public async Task<Comments?> HandleAsync(GetCommentsByIdQuery query)
        {
            var filter = Builders<Comments>.Filter.Eq(n => n.Id, query.Id);
            return await _context.Comments.Find(filter).FirstOrDefaultAsync();
        }
    }
}
