using BlazorApp.Application.Common.v2.Interfaces;
using BlazorApp.Application.Queries.v2;
using BlazorApp.Domain.Models.v2;
using LiteBus;

namespace BlazorApp.Application.Handlers.v2
{
    public class GetAllRecordStatusQueryHandler : IQueryHandler<GetAllRecordStatusQuery, List<RecordStatus>>
    {
        private readonly IApplicationDbContext _context;
        public GetAllRecordStatusQueryHandler(IApplicationDbContext context) => _context = context;

        public async Task<List<RecordStatus>> HandleAsync(GetAllRecordStatusQuery query)
        {
            // Reuse the existing method on the context
            return await _context.GetRecordStatusRecordsAsync();
        }
    }
}
