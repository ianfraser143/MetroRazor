using BlazorApp.Web.Data.Models;
using LiteBus;

namespace BlazorApp.Api.Commands
{
    public class CreateBuildingsCommand : ICommand
    {
        public Buildings Buildings { get; }
        public CreateBuildingsCommand(Buildings buildings) => Buildings = buildings;
    }
}


