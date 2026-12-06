using BlazorApp.Domain.Models.v2;
using LiteBus;

namespace BlazorApp.Application.Commands.v2
{
    public class UpdateBuildingTypesCommand : ICommand
    {
        public BuildingTypes BuildingTypes { get; }
        public UpdateBuildingTypesCommand(BuildingTypes buildingTypes) => BuildingTypes = buildingTypes;
    }
}