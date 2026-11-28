using BlazorApp.Application.Commands.v1;
using BlazorApp.Application.Common.v1.Interfaces;
using LiteBus;

namespace BlazorApp.Application.Handlers.v1
{
    public class CreateNimsCommandHandler : ICommandHandler<CreateNimsCommand>
    {
        private readonly IApplicationDbContext _context;
        public CreateNimsCommandHandler(IApplicationDbContext context) => _context = context;

        public async Task HandleAsync(CreateNimsCommand command)
        {
            // Insert the new NIMS document into the collection
            await _context.Nims.InsertOneAsync(command.Nims);
        }
    }
}

