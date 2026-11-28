using BlazorApp.Domain.Models.v1;
using LiteBus;

namespace BlazorApp.Application.Commands.v1
{
    public class CreateBuildingTypesCommand : ICommand
    {
        public BuildingTypes BuildingTypes { get; }
        public CreateBuildingTypesCommand(BuildingTypes buildingTypes) => BuildingTypes = buildingTypes;
    }
}


