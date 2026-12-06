using BlazorApp.Application.Commands.v2;
using BlazorApp.Application.Common.v2.Interfaces;
using BlazorApp.Domain.Models.v2;
using LiteBus;
using MongoDB.Driver;

namespace BlazorApp.Application.Handlers.v2
{
    public class UpdateNFIRSCommandHandler : ICommandHandler<UpdateNFIRSCommand>
    {
        private readonly IApplicationDbContext _context;
        public UpdateNFIRSCommandHandler(IApplicationDbContext context) => _context = context;

        public async Task HandleAsync(UpdateNFIRSCommand command)
        {
            var filter = Builders<NFIRS>.Filter.Eq(n => n.Id, command.NFIRS.Id);
            await _context.NFIRS.ReplaceOneAsync(filter, command.NFIRS);
        }
    }
}
