using BlazorApp.Application.Commands.v1;
using BlazorApp.Application.Common.v1.Interfaces;
using LiteBus;

namespace BlazorApp.Application.Handlers.v1
{
    public class CreateSuitesCommandHandler : ICommandHandler<CreateSuitesCommand>
    {
        private readonly IApplicationDbContext _context;
        public CreateSuitesCommandHandler(IApplicationDbContext context) => _context = context;

        public async Task HandleAsync(CreateSuitesCommand command)
        {
            // Insert the new Suites document into the collection
            await _context.Suites.InsertOneAsync(command.Suites);
        }
    }
}

