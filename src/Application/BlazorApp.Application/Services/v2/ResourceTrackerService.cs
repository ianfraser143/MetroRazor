#nullable enable
using BlazorApp.Application.Common.v2.Interfaces;
using BlazorApp.Application.Common.v2.Interfaces.Services;
using BlazorApp.Domain.Models.v2;
using MongoDB.Driver;

namespace BlazorApp.Application.Services.v2
{
    public class ResourceTrackerService : IResourceTrackerService
    {
        private readonly IApplicationDbContext _context;

        public ResourceTrackerService(IApplicationDbContext context)
        {
            _context = context;
        }

        public List<ResourceTracker> Get()
        {
            return _context.ResourceTracker.Find(FilterDefinition<ResourceTracker>.Empty).ToList();
        }

        public ResourceTracker? Get(string id)
        {
            return _context.ResourceTracker.Find(x => x.Id == id).FirstOrDefault();
        }

        public ResourceTracker Create(ResourceTracker resourceTracker)
        {
            _context.ResourceTracker.InsertOne(resourceTracker);
            return resourceTracker;
        }

        public void Update(string id, ResourceTracker updatedResourceTracker)
        {
            _context.ResourceTracker.ReplaceOne(x => x.Id == id, updatedResourceTracker);
        }

        public void Delete(ResourceTracker resourceTrackerForDeletion)
        {
            if (resourceTrackerForDeletion.Id != null)
            {
                Delete(resourceTrackerForDeletion.Id);
            }
        }

        public void Delete(string id)
        {
            _context.ResourceTracker.DeleteOne(x => x.Id == id);
        }
    }
}