using BlazorApp.Application.Commands.v2;
using BlazorApp.Application.Common.v2.Interfaces;
using LiteBus;

namespace BlazorApp.Application.Handlers.v2
{
    public class CreateAppAccountsCommandHandler : ICommandHandler<CreateAppAccountsCommand>
    {
        private readonly IApplicationDbContext _context;
        public CreateAppAccountsCommandHandler(IApplicationDbContext context) => _context = context;

        public async Task HandleAsync(CreateAppAccountsCommand command)
        {
            // Insert the new AppAccounts document into the collection
            await _context.AppAccounts.InsertOneAsync(command.AppAccounts);
        }
    }
}
