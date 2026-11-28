using BlazorApp.Application.Commands.v1;
using BlazorApp.Application.Common.v1.Interfaces;
using BlazorApp.Domain.Models.v1;
using LiteBus;
using MongoDB.Driver;

namespace BlazorApp.Application.Handlers.v1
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




