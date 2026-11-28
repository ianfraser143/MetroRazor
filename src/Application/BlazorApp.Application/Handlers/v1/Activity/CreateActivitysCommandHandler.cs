using BlazorApp.Application.Commands.v1;
using BlazorApp.Application.Common.v1.Interfaces;
using LiteBus;

namespace BlazorApp.Application.Handlers.v1
{
    public class CreateActivitysCommandHandler : ICommandHandler<CreateActivitysCommand>
    {
        private readonly IApplicationDbContext _context;
        public CreateActivitysCommandHandler(IApplicationDbContext context) => _context = context;

        public async Task HandleAsync(CreateActivitysCommand command)
        {
            // Insert the new Activity document into the collection
            await _context.Activities.InsertOneAsync(command.Activities);
        }
    }
}


