using BlazorApp.Api.Commands;
using BlazorApp.Application.Commands;
using BlazorApp.Application.Common.Interfaces;
using BlazorApp.Web.Data.Models;
using LiteBus;
using MongoDB.Driver;

namespace BlazorApp.Application.Handlers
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




