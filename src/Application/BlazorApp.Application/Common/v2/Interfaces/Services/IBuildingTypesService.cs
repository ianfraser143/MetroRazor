#nullable enable
using BlazorApp.Domain.Models.v2;

namespace BlazorApp.Application.Common.v2.Interfaces.Services
{
    public interface IBuildingTypesService
    {
        List<BuildingTypes> Get();
        BuildingTypes? Get(string id);
        BuildingTypes Create(BuildingTypes buildingTypes);
        void Update(string id, BuildingTypes updatedBuildingTypes);
        void Delete(BuildingTypes buildingTypesForDeletion);
        void Delete(string id);
    }
}