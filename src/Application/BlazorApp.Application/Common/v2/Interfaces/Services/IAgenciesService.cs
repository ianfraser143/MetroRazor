#nullable enable
using BlazorApp.Domain.Models.v2;

namespace BlazorApp.Application.Common.v2.Interfaces.Services
{
    public interface IAgenciesService
    {
        List<Agencies> Get();
        Agencies? Get(string id);
        Agencies Create(Agencies agencies);
        void Update(string id, Agencies updatedAgencies);
        void Delete(Agencies agenciesForDeletion);
        void Delete(string id);
    }
}