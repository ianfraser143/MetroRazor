#nullable enable
using BlazorApp.Domain.Models.v1;

namespace BlazorApp.Application.Common.v1.Interfaces.Services
{
    public interface INimsService
    {
        List<Nims> Get();
        Nims? Get(string id);
        Nims Create(Nims nims);
        void Update(string id, Nims updatedNims);
        void Delete(Nims nimsForDeletion);
        void Delete(string id);
    }
}

