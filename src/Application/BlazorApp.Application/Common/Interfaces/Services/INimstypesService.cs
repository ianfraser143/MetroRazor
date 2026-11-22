#nullable enable
using BlazorApp.Web.Data.Models;

namespace BlazorApp.Application.Common.Interfaces.Services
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

