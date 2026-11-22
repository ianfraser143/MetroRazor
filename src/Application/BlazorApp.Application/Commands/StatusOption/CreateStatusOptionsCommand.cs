using BlazorApp.Web.Data.Models;
using LiteBus;

namespace BlazorApp.Api.Commands
{
    public class CreateStatusOptionsCommand : ICommand
    {
        public StatusOptions StatusOptions { get; }
        public CreateStatusOptionsCommand(StatusOptions statusOptions) => StatusOptions = statusOptions;
    }
}



