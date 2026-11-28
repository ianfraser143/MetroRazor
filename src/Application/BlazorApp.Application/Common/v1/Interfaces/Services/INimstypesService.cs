#nullable enable
using BlazorApp.Domain.Models.v1;

namespace BlazorApp.Application.Common.v1.Interfaces.Services
{
    public interface INimstypesService
    {
        List<Nimstypes> Get();
        Nimstypes? Get(string id);
        Nimstypes Create(Nimstypes nimstypes);
        void Update(string id, Nimstypes updatedNimstypes);
        void Delete(Nimstypes nimstypesForDeletion);
        void Delete(string id);
    }
}

