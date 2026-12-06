#nullable enable
using BlazorApp.Application.Common.v2.Interfaces;
using BlazorApp.Application.Common.v2.Interfaces.Services;
using BlazorApp.Domain.Models.v2;
using MongoDB.Driver;

namespace BlazorApp.Application.Services.v2
{
    public class BuildingTypesService : IBuildingTypesService
    {
        private readonly IApplicationDbContext _context;

        public BuildingTypesService(IApplicationDbContext context)
        {
            _context = context;
        }

        public List<BuildingTypes> Get()
        {
            return _context.BuildingTypes.Find(FilterDefinition<BuildingTypes>.Empty).ToList();
        }

        public BuildingTypes? Get(string id)
        {
            return _context.BuildingTypes.Find(x => x.Id == id).FirstOrDefault();
        }

        public BuildingTypes Create(BuildingTypes buildingType)
        {
            _context.BuildingTypes.InsertOne(buildingType);
            return buildingType;
        }

        public void Update(string id, BuildingTypes updatedBuildingTypes)
        {
            _context.BuildingTypes.ReplaceOne(x => x.Id == id, updatedBuildingTypes);
        }

        public void Delete(BuildingTypes buildingTypesForDeletion)
        {
            if (buildingTypesForDeletion.Id != null)
            {
                Delete(buildingTypesForDeletion.Id);
            }
        }

        public void Delete(string id)
        {
            _context.BuildingTypes.DeleteOne(x => x.Id == id);
        }
    }
}