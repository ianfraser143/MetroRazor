using BlazorApp.Application.Commands.v1;
using BlazorApp.Application.Common.v1.Interfaces;
using LiteBus;

namespace BlazorApp.Application.Handlers.v1
{
    public class CreateNimscategorysCommandHandler : ICommandHandler<CreateNimscategorysCommand>
    {
        private readonly IApplicationDbContext _context;
        public CreateNimscategorysCommandHandler(IApplicationDbContext context) => _context = context;

        public async Task HandleAsync(CreateNimscategorysCommand command)
        {
            // Insert the new Nimscategorys document into the collection
            await _context.Nimscategories.InsertOneAsync(command.Nimscategories);
        }
    }
}




