using BlazorApp.Web.Data.Models;
using LiteBus;

namespace BlazorApp.Application.Commands
{
    public class UpdateStatusOptionsCommand : ICommand
    {
        public StatusOptions StatusOptions { get; }
        public UpdateStatusOptionsCommand(StatusOptions statusOptions) => StatusOptions = statusOptions;
    }
}



