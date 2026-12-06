#nullable enable
using BlazorApp.Domain.Models.v2;

namespace BlazorApp.Application.Common.v2.Interfaces.Services
{
    public interface IResourceTrackerService
    {
        List<ResourceTracker> Get();
        ResourceTracker? Get(string id);
        ResourceTracker Create(ResourceTracker resourceTracker);
        void Update(string id, ResourceTracker updatedResourceTracker);
        void Delete(ResourceTracker resourceTrackerForDeletion);
        void Delete(string id);
    }
}