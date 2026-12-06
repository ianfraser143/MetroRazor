#nullable enable
using BlazorApp.Domain.Models.v2;

namespace BlazorApp.Application.Common.v2.Interfaces.Services
{
    public interface IActivitesService
    {
        List<Activites> Get();
        Activites? Get(string id);
        Activites Create(Activites activites);
        void Update(string id, Activites updatedActivites);
        void Delete(Activites activitesForDeletion);
        void Delete(string id);
    }
}