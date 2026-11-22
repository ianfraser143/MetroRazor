using BlazorApp.Api.Queries;
using BlazorApp.Application.Common.Interfaces;
using BlazorApp.Application.Queries;
using BlazorApp.Web.Data.Models;
using LiteBus;
using MongoDB.Driver;

namespace BlazorApp.Application.Handlers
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


