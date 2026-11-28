#nullable enable
using BlazorApp.Domain.Models.v1;

namespace BlazorApp.Application.Common.v1.Interfaces.Services
{
    public interface IActivitysService
    {
        List<Activitys> Get();
        Activitys? Get(string id);
        Activitys Create(Activitys activities);
        void Update(string id, Activitys updatedActivities);
        void Delete(Activitys activitiesForDeletion);
        void Delete(string id);
    }
}
