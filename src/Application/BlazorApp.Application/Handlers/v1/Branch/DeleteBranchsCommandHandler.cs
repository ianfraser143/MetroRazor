using BlazorApp.Application.Commands.v1;
using BlazorApp.Application.Common.v1.Interfaces;
using BlazorApp.Domain.Models.v1;
using LiteBus;
using MongoDB.Driver;

namespace BlazorApp.Application.Handlers.v1
{
    public class DeleteBranchsCommandHandler : ICommandHandler<DeleteBranchsCommand>
    {
        private readonly IApplicationDbContext _context;
        public DeleteBranchsCommandHandler(IApplicationDbContext context) => _context = context;

        public async Task HandleAsync(DeleteBranchsCommand command)
        {
            var filter = Builders<Branchs>.Filter.Eq(n => n.Id, command.Id);
            await _context.Branches.DeleteOneAsync(filter);
        }
    }
}




