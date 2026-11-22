using BlazorApp.Api.Commands;
using BlazorApp.Application.Common.Interfaces;
using LiteBus;

namespace BlazorApp.Api.Handlers
{
    public class CreateBuildingsCommandHandler : ICommandHandler<CreateBuildingsCommand>
    {
        private readonly IApplicationDbContext _context;
        public CreateBuildingsCommandHandler(IApplicationDbContext context) => _context = context;

        public async Task HandleAsync(CreateBuildingsCommand command)
        {
            // Insert the new Buildings document into the collection
            await _context.Buildings.InsertOneAsync(command.Buildings);
        }
    }
}

