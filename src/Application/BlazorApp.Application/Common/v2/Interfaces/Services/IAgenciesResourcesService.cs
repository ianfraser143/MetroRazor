#nullable enable
using BlazorApp.Domain.Models.v2;

namespace BlazorApp.Application.Common.v2.Interfaces.Services
{
    public interface IAgenciesResourcesService
    {
        List<AgenciesResources> Get();
        AgenciesResources? Get(string id);
        AgenciesResources Create(AgenciesResources agenciesResources);
        void Update(string id, AgenciesResources updatedAgenciesResources);
        void Delete(AgenciesResources agenciesResourcesForDeletion);
        void Delete(string id);
    }
}