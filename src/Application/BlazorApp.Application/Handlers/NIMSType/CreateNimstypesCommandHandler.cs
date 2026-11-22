using BlazorApp.Api.Commands;
using BlazorApp.Application.Common.Interfaces;
using LiteBus;

namespace BlazorApp.Api.Handlers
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


