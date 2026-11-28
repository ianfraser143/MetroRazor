using BlazorApp.Application.Commands.v1;
using BlazorApp.Application.Common.v1.Interfaces;
using LiteBus;

namespace BlazorApp.Application.Handlers.v1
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

