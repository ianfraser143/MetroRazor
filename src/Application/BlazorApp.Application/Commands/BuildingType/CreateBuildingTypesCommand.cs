using BlazorApp.Web.Data.Models;
using LiteBus;

namespace BlazorApp.Api.Commands
{
    public class CreateBuildingTypesCommand : ICommand
    {
        public BuildingTypes BuildingTypes { get; }
        public CreateBuildingTypesCommand(BuildingTypes buildingTypes) => BuildingTypes = buildingTypes;
    }
}


