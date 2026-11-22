using BlazorApp.Api.Commands;
using BlazorApp.Application.Common.Interfaces;
using LiteBus;

namespace BlazorApp.Api.Handlers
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


