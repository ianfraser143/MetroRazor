using BlazorApp.Application.Commands.v2;
using BlazorApp.Application.Common.v2.Interfaces;
using LiteBus;

namespace BlazorApp.Application.Handlers.v2
{
    public class CreateDispatchCommandHandler : ICommandHandler<CreateDispatchCommand>
    {
        private readonly IApplicationDbContext _context;
        public CreateDispatchCommandHandler(IApplicationDbContext context) => _context = context;

        public async Task HandleAsync(CreateDispatchCommand command)
        {
            // Insert the new Dispatch document into the collection
            await _context.Dispatch.InsertOneAsync(command.Dispatch);
        }
    }
}
