using BlazorApp.Application.Commands.v1;
using BlazorApp.Application.Common.v1.Interfaces;
using LiteBus;

namespace BlazorApp.Application.Handlers.v1
{
    public class CreateNimstypesCommandHandler : ICommandHandler<CreateNimstypesCommand>
    {
        private readonly IApplicationDbContext _context;
        public CreateNimstypesCommandHandler(IApplicationDbContext context) => _context = context;

        public async Task HandleAsync(CreateNimstypesCommand command)
        {
            // Insert the new Nimstypes document into the collection
            await _context.Nimstypes.InsertOneAsync(command.Nimstypes);
        }
    }
}


