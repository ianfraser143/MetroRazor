#nullable enable
using BlazorApp.Domain.Models.v1;

namespace BlazorApp.Application.Common.v1.Interfaces.Services
{
    public interface IStatusOptionsService
    {
        List<StatusOptions> Get();
        StatusOptions? Get(string id);
        StatusOptions Create(StatusOptions statusOptions);
        void Update(string id, StatusOptions updatedStatusOptions);
        void Delete(StatusOptions statusOptionsForDeletion);
        void Delete(string id);
    }
}

