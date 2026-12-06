using BlazorApp.Application.Commands.v2;
using BlazorApp.Application.Common.v2.Interfaces;
using BlazorApp.Domain.Models.v2;
using LiteBus;
using MongoDB.Driver;

namespace BlazorApp.Application.Handlers.v2
{
    public class DeleteNFIRSCommandHandler : ICommandHandler<DeleteNFIRSCommand>
    {
        private readonly IApplicationDbContext _context;
        public DeleteNFIRSCommandHandler(IApplicationDbContext context) => _context = context;

        public async Task HandleAsync(DeleteNFIRSCommand command)
        {
            var filter = Builders<NFIRS>.Filter.Eq(n => n.Id, command.Id);
            await _context.NFIRS.DeleteOneAsync(filter);
        }
    }
}
