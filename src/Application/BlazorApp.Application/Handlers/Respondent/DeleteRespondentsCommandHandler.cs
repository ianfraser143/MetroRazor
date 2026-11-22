using BlazorApp.Api.Commands;
using BlazorApp.Application.Commands;
using BlazorApp.Application.Common.Interfaces;
using BlazorApp.Web.Data.Models;
using LiteBus;
using MongoDB.Driver;

namespace BlazorApp.Application.Handlers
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


