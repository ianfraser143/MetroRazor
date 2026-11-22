using BlazorApp.Web.Data.Models;
using LiteBus;

namespace BlazorApp.Application.Commands
{
    public class UpdateBuildingsCommand : ICommand
    {
        public Buildings Buildings { get; }
        public UpdateBuildingsCommand(Buildings buildings) => Buildings = buildings;
    }
}


