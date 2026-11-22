using BlazorApp.Api.Commands;
using BlazorApp.Application.Common.Interfaces;
using LiteBus;

namespace BlazorApp.Api.Handlers
{
    public class CreateAgencysCommandHandler : ICommandHandler<CreateAgencysCommand>
    {
        private readonly IApplicationDbContext _context;
        public CreateAgencysCommandHandler(IApplicationDbContext context) => _context = context;

        public async Task HandleAsync(CreateAgencysCommand command)
        {
            // Insert the new Agencys document into the collection
            await _context.Agencies.InsertOneAsync(command.Agencies);
        }
    }
}


