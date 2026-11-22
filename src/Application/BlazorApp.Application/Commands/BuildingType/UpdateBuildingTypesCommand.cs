using BlazorApp.Web.Data.Models;
using LiteBus;

namespace BlazorApp.Application.Commands
{
    public class UpdateBuildingTypesCommand : ICommand
    {
        public BuildingTypes BuildingTypes { get; }
        public UpdateBuildingTypesCommand(BuildingTypes buildingTypes) => BuildingTypes = buildingTypes;
    }
}


