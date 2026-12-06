using BlazorApp.Application.Commands.v2;
using BlazorApp.Application.Common.v2.Interfaces;
using LiteBus;

namespace BlazorApp.Application.Handlers.v2
{
    public class CreateAreaStatusCommandHandler : ICommandHandler<CreateAreaStatusCommand>
    {
        private readonly IApplicationDbContext _context;
        public CreateAreaStatusCommandHandler(IApplicationDbContext context) => _context = context;

        public async Task HandleAsync(CreateAreaStatusCommand command)
        {
            // Insert the new AreaStatus document into the collection
            await _context.AreaStatus.InsertOneAsync(command.AreaStatus);
        }
    }
}
