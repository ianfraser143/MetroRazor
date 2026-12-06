using BlazorApp.Application.Commands.v2;
using BlazorApp.Application.Common.v2.Interfaces;
using LiteBus;

namespace BlazorApp.Application.Handlers.v2
{
    public class CreateNFIRSCommandHandler : ICommandHandler<CreateNFIRSCommand>
    {
        private readonly IApplicationDbContext _context;
        public CreateNFIRSCommandHandler(IApplicationDbContext context) => _context = context;

        public async Task HandleAsync(CreateNFIRSCommand command)
        {
            // Insert the new NFIRS document into the collection
            await _context.NFIRS.InsertOneAsync(command.NFIRS);
        }
    }
}
