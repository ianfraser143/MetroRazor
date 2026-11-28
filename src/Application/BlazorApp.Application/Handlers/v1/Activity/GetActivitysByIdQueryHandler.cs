using BlazorApp.Application.Common.v1.Interfaces;
using BlazorApp.Application.Queries.v1;
using BlazorApp.Domain.Models.v1;
using LiteBus;
using MongoDB.Driver;

namespace BlazorApp.Application.Handlers.v1
{
    public class GetActivitysByIdQueryHandler : IQueryHandler<GetActivitysByIdQuery, Activitys?>
    {
        private readonly IApplicationDbContext _context;
        public GetActivitysByIdQueryHandler(IApplicationDbContext context) => _context = context;

        public async Task<Activitys?> HandleAsync(GetActivitysByIdQuery query)
        {
            var filter = Builders<Activitys>.Filter.Eq(n => n.Id, query.Id);
            return await _context.Activities.Find(filter).FirstOrDefaultAsync();
        }
    }
}


