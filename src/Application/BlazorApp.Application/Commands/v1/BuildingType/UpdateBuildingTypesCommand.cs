using BlazorApp.Domain.Models.v1;
using LiteBus;

namespace BlazorApp.Application.Commands.v1
{
    public class UpdateBuildingTypesCommand : ICommand
    {
        public BuildingTypes BuildingTypes { get; }
        public UpdateBuildingTypesCommand(BuildingTypes buildingTypes) => BuildingTypes = buildingTypes;
    }
}


