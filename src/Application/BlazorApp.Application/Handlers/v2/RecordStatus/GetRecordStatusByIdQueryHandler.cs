using BlazorApp.Application.Common.v2.Interfaces;
using BlazorApp.Application.Queries.v2;
using BlazorApp.Domain.Models.v2;
using LiteBus;
using MongoDB.Driver;

namespace BlazorApp.Application.Handlers.v2
{
    public class GetRecordStatusByIdQueryHandler : IQueryHandler<GetRecordStatusByIdQuery, RecordStatus?>
    {
        private readonly IApplicationDbContext _context;
        public GetRecordStatusByIdQueryHandler(IApplicationDbContext context) => _context = context;

        public async Task<RecordStatus?> HandleAsync(GetRecordStatusByIdQuery query)
        {
            var filter = Builders<RecordStatus>.Filter.Eq(n => n.Id, query.Id);
            return await _context.RecordStatus.Find(filter).FirstOrDefaultAsync();
        }
    }
}
