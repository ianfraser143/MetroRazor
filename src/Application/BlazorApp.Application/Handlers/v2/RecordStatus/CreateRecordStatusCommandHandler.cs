using BlazorApp.Application.Commands.v2;
using BlazorApp.Application.Common.v2.Interfaces;
using LiteBus;

namespace BlazorApp.Application.Handlers.v2
{
    public class CreateRecordStatusCommandHandler : ICommandHandler<CreateRecordStatusCommand>
    {
        private readonly IApplicationDbContext _context;
        public CreateRecordStatusCommandHandler(IApplicationDbContext context) => _context = context;

        public async Task HandleAsync(CreateRecordStatusCommand command)
        {
            // Insert the new RecordStatus document into the collection
            await _context.RecordStatus.InsertOneAsync(command.RecordStatus);
        }
    }
}
