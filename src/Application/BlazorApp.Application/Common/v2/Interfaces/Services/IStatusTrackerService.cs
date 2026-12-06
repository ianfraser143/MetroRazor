#nullable enable
using BlazorApp.Domain.Models.v2;

namespace BlazorApp.Application.Common.v2.Interfaces.Services
{
    public interface IStatusTrackerService
    {
        List<StatusTracker> Get();
        StatusTracker? Get(string id);
        StatusTracker Create(StatusTracker statusTracker);
        void Update(string id, StatusTracker updatedStatusTracker);
        void Delete(StatusTracker statusTrackerForDeletion);
        void Delete(string id);
    }
}