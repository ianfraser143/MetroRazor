using BlazorApp.Domain.Models.v2;
using LiteBus;

namespace BlazorApp.Application.Commands.v2
{
    public class UpdateBuildingsCommand : ICommand
    {
        public Buildings Buildings { get; }
        public UpdateBuildingsCommand(Buildings buildings) => Buildings = buildings;
    }
}