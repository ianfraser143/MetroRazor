using BlazorApp.Domain.Models.v1;
using LiteBus;

namespace BlazorApp.Application.Commands.v1
{
    public class CreateStatusOptionsCommand : ICommand
    {
        public StatusOptions StatusOptions { get; }
        public CreateStatusOptionsCommand(StatusOptions statusOptions) => StatusOptions = statusOptions;
    }
}



