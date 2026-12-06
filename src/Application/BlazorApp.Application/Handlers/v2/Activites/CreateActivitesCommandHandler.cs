using BlazorApp.Application.Commands.v2;
using BlazorApp.Application.Common.v2.Interfaces;
using LiteBus;

namespace BlazorApp.Application.Handlers.v2
{
    public class CreateActivitesCommandHandler : ICommandHandler<CreateActivitesCommand>
    {
        private readonly IApplicationDbContext _context;
        public CreateActivitesCommandHandler(IApplicationDbContext context) => _context = context;

        public async Task HandleAsync(CreateActivitesCommand command)
        {
            // Insert the new Activites document into the collection
            await _context.Activites.InsertOneAsync(command.Activites);
        }
    }
}
