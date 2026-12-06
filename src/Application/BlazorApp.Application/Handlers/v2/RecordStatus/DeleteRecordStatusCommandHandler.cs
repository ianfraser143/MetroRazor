using BlazorApp.Application.Commands.v2;
using BlazorApp.Application.Common.v2.Interfaces;
using BlazorApp.Domain.Models.v2;
using LiteBus;
using MongoDB.Driver;

namespace BlazorApp.Application.Handlers.v2
{
    public class DeleteRecordStatusCommandHandler : ICommandHandler<DeleteRecordStatusCommand>
    {
        private readonly IApplicationDbContext _context;
        public DeleteRecordStatusCommandHandler(IApplicationDbContext context) => _context = context;

        public async Task HandleAsync(DeleteRecordStatusCommand command)
        {
            var filter = Builders<RecordStatus>.Filter.Eq(n => n.Id, command.Id);
            await _context.RecordStatus.DeleteOneAsync(filter);
        }
    }
}
