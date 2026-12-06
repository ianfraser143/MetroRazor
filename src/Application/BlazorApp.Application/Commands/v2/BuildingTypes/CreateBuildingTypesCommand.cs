using BlazorApp.Domain.Models.v2;
using LiteBus;

namespace BlazorApp.Application.Commands.v2
{
    public class CreateBuildingTypesCommand : ICommand
    {
        public BuildingTypes BuildingTypes { get; }
        public CreateBuildingTypesCommand(BuildingTypes buildingTypes) => BuildingTypes = buildingTypes;
    }
}