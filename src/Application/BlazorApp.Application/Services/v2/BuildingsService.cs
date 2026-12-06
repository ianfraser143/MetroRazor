#nullable enable
using BlazorApp.Application.Common.v2.Interfaces;
using BlazorApp.Application.Common.v2.Interfaces.Services;
using BlazorApp.Domain.Models.v2;
using MongoDB.Driver;

namespace BlazorApp.Application.Services.v2
{
    public class BuildingsService : IBuildingsService
    {
        private readonly IApplicationDbContext _context;

        public BuildingsService(IApplicationDbContext context)
        {
            _context = context;
        }

        public List<Buildings> Get()
        {
            return _context.GetBuildingsRecordsAsync().GetAwaiter().GetResult();
        }

        public Buildings? Get(string id)
        {
            return _context.GetBuildingRecordAsync(id).GetAwaiter().GetResult();
        }

        public Buildings Create(Buildings buildings)
        {
            buildings.UpdateBuildingTypeIds();
            _context.Buildings.InsertOne(buildings);
            return buildings;
        }

        public void Update(string id, Buildings updatedBuildings)
        {
            updatedBuildings.UpdateBuildingTypeIds();
            _context.Buildings.ReplaceOne(x => x.Id == id, updatedBuildings);
        }

        public void Delete(Buildings buildingsForDeletion)
        {
            if (buildingsForDeletion.Id != null)
            {
                Delete(buildingsForDeletion.Id);
            }
        }

        public void Delete(string id)
        {
            _context.Buildings.DeleteOne(x => x.Id == id);
        }
    }
}