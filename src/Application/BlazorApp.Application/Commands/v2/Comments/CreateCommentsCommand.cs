using BlazorApp.Domain.Models.v2;
using LiteBus;

namespace BlazorApp.Application.Commands.v2
{
    public class CreateCommentsCommand : ICommand
    {
        public Comments Comments { get; }
        public CreateCommentsCommand(Comments comments) => Comments = comments;
    }

    public class UpdateCommentsCommand : ICommand
    {
        public Comments Comments { get; }
        public UpdateCommentsCommand(Comments comments) => Comments = comments;
    }
}
