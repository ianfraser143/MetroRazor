using BlazorApp.Application.Commands.v2;
using BlazorApp.Application.Common.v2.Interfaces;
using BlazorApp.Domain.Models.v2;
using LiteBus;
using MongoDB.Driver;

namespace BlazorApp.Application.Handlers.v2
{
    public class DeleteAppAccountsCommandHandler : ICommandHandler<DeleteAppAccountsCommand>
    {
        private readonly IApplicationDbContext _context;
        public DeleteAppAccountsCommandHandler(IApplicationDbContext context) => _context = context;

        public async Task HandleAsync(DeleteAppAccountsCommand command)
        {
            var filter = Builders<AppAccounts>.Filter.Eq(n => n.Id, command.Id);
            await _context.AppAccounts.DeleteOneAsync(filter);
        }
    }
}
