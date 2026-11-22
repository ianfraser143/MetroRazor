using BlazorApp.Api.Commands;
using BlazorApp.Application.Common.Interfaces;
using LiteBus;

namespace BlazorApp.Api.Handlers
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

