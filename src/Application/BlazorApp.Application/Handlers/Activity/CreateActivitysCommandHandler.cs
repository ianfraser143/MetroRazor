using BlazorApp.Api.Commands;
using BlazorApp.Application.Commands;
using BlazorApp.Application.Common.Interfaces;
using LiteBus;

namespace BlazorApp.Application.Handlers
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


