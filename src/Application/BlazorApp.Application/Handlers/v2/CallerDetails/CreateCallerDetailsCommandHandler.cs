//using BlazorApp.Application.Commands.v1;
using BlazorApp.Application.Commands.v2;
using BlazorApp.Application.Common.v2.Interfaces;
using LiteBus;

namespace BlazorApp.Application.Handlers.v2
{
    public class CreateCallerDetailsCommandHandler : ICommandHandler<CreateCallerDetailsCommand>
    {
        private readonly IApplicationDbContext _context;
        public CreateCallerDetailsCommandHandler(IApplicationDbContext context) => _context = context;

        public async Task HandleAsync(CreateCallerDetailsCommand command)
        {
            // Insert the new CallerDetails document into the collection
            await _context.CallerDetails.InsertOneAsync(command.CallerDetails);
        }
    }
}

