using BlazorApp.Domain.Models.v1;
using LiteBus;

namespace BlazorApp.Application.Commands.v1
{
    public class UpdateBuildingsCommand : ICommand
    {
        public Buildings Buildings { get; }
        public UpdateBuildingsCommand(Buildings buildings) => Buildings = buildings;
    }
}


