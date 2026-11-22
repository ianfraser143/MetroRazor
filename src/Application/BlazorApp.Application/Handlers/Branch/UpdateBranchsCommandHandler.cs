using BlazorApp.Api.Commands;
using BlazorApp.Application.Commands;
using BlazorApp.Application.Common.Interfaces;
using BlazorApp.Web.Data.Models;
using LiteBus;
using MongoDB.Driver;

namespace BlazorApp.Application.Handlers
{
    public class UpdateBranchsCommandHandler : ICommandHandler<UpdateBranchsCommand>
    {
        private readonly IApplicationDbContext _context;
        public UpdateBranchsCommandHandler(IApplicationDbContext context) => _context = context;

        public async Task HandleAsync(UpdateBranchsCommand command)
        {
            var filter = Builders<Branchs>.Filter.Eq(n => n.Id, command.Branches.Id);
            await _context.Branches.ReplaceOneAsync(filter, command.Branches);
        }
    }
}




