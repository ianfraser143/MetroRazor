using BlazorApp.Application.Commands.v2;
using BlazorApp.Application.Common.v2.Interfaces;
using BlazorApp.Domain.Models.v2;
using LiteBus;
using MongoDB.Driver;

namespace BlazorApp.Application.Handlers.v2
{
    public class UpdateAppAccountsCommandHandler : ICommandHandler<UpdateAppAccountsCommand>
    {
        private readonly IApplicationDbContext _context;
        public UpdateAppAccountsCommandHandler(IApplicationDbContext context) => _context = context;

        public async Task HandleAsync(UpdateAppAccountsCommand command)
        {
            var filter = Builders<AppAccounts>.Filter.Eq(n => n.Id, command.AppAccounts.Id);
            await _context.AppAccounts.ReplaceOneAsync(filter, command.AppAccounts);
        }
    }
}
