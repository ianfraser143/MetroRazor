using BlazorApp.Domain.Models.v1;
using LiteBus;

namespace BlazorApp.Application.Commands.v1
{
    public class UpdateStatusOptionsCommand : ICommand
    {
        public StatusOptions StatusOptions { get; }
        public UpdateStatusOptionsCommand(StatusOptions statusOptions) => StatusOptions = statusOptions;
    }
}



