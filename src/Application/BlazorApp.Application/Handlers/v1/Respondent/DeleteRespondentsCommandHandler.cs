using BlazorApp.Application.Commands.v1;
using BlazorApp.Application.Common.v1.Interfaces;
using BlazorApp.Domain.Models.v1;
using LiteBus;
using MongoDB.Driver;

namespace BlazorApp.Application.Handlers.v1
{
    public class DeleteRespondentsCommandHandler : ICommandHandler<DeleteRespondentsCommand>
    {
        private readonly IApplicationDbContext _context;
        public DeleteRespondentsCommandHandler(IApplicationDbContext context) => _context = context;

        public async Task HandleAsync(DeleteRespondentsCommand command)
        {
            var filter = Builders<Respondents>.Filter.Eq(n => n.Id, command.Id);
            await _context.Respondents.DeleteOneAsync(filter);
        }
    }
}


