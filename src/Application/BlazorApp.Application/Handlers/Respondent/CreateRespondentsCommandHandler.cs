using BlazorApp.Api.Commands;
using BlazorApp.Application.Common.Interfaces;
using LiteBus;

namespace BlazorApp.Api.Handlers
{
    public class CreateRespondentsCommandHandler : ICommandHandler<CreateRespondentsCommand>
    {
        private readonly IApplicationDbContext _context;
        public CreateRespondentsCommandHandler(IApplicationDbContext context) => _context = context;

        public async Task HandleAsync(CreateRespondentsCommand command)
        {
            // Insert the new Respondents document into the collection
            await _context.Respondents.InsertOneAsync(command.Respondents);
        }
    }
}

