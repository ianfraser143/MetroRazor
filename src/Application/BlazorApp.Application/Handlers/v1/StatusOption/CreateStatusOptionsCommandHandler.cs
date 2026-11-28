using BlazorApp.Application.Commands.v1;
using BlazorApp.Application.Common.v1.Interfaces;
using LiteBus;

namespace BlazorApp.Application.Handlers.v1
{
    public class CreateStatusOptionsCommandHandler : ICommandHandler<CreateStatusOptionsCommand>
    {
        private readonly IApplicationDbContext _context;
        public CreateStatusOptionsCommandHandler(IApplicationDbContext context) => _context = context;

        public async Task HandleAsync(CreateStatusOptionsCommand command)
        {
            // Insert the new StatusOptions document into the collection
            await _context.StatusOptions.InsertOneAsync(command.StatusOptions);
        }
    }
}


