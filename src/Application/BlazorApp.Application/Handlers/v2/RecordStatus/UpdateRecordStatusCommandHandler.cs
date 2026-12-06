using BlazorApp.Application.Commands.v2;
using BlazorApp.Application.Common.v2.Interfaces;
using BlazorApp.Domain.Models.v2;
using LiteBus;
using MongoDB.Driver;

namespace BlazorApp.Application.Handlers.v2
{
    public class UpdateRecordStatusCommandHandler : ICommandHandler<UpdateRecordStatusCommand>
    {
        private readonly IApplicationDbContext _context;
        public UpdateRecordStatusCommandHandler(IApplicationDbContext context) => _context = context;

        public async Task HandleAsync(UpdateRecordStatusCommand command)
        {
            var filter = Builders<RecordStatus>.Filter.Eq(n => n.Id, command.RecordStatus.Id);
            await _context.RecordStatus.ReplaceOneAsync(filter, command.RecordStatus);
        }
    }
}
