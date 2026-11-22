using BlazorApp.Api.Commands;
using BlazorApp.Application.Common.Interfaces;
using LiteBus;

namespace BlazorApp.Api.Handlers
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



