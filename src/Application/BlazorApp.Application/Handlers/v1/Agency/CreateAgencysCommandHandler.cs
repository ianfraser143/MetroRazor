using BlazorApp.Application.Commands.v1;
using BlazorApp.Application.Common.v1.Interfaces;
using LiteBus;

namespace BlazorApp.Application.Handlers.v1
{
    public class CreateAgencysCommandHandler : ICommandHandler<CreateAgencysCommand>
    {
        private readonly IApplicationDbContext _context;
        public CreateAgencysCommandHandler(IApplicationDbContext context) => _context = context;

        public async Task HandleAsync(CreateAgencysCommand command)
        {
            // Insert the new Agencys document into the collection
            await _context.Agencys.InsertOneAsync(command.Agencys);
        }
    }
}


