using BlazorApp.Application.Commands.v1;
using BlazorApp.Application.Common.v1.Interfaces;
using LiteBus;

namespace BlazorApp.Application.Handlers.v1
{
    public class CreateBranchsCommandHandler : ICommandHandler<CreateBranchsCommand>
    {
        private readonly IApplicationDbContext _context;
        public CreateBranchsCommandHandler(IApplicationDbContext context) => _context = context;

        public async Task HandleAsync(CreateBranchsCommand command)
        {
            // Insert the new Branchs document into the collection
            await _context.Branches.InsertOneAsync(command.Branches);
        }
    }
}



