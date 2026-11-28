#nullable enable
using BlazorApp.Domain.Models.v1;

namespace BlazorApp.Application.Common.v1.Interfaces.Services
{
    public interface IAgencysService
    {
        List<Agencys> Get();
        Agencys? Get(string id);
        Agencys Create(Agencys agencys);
        void Update(string id, Agencys updatedAgencys);
        void Delete(Agencys agencysForDeletion);
        void Delete(string id);
    }
}
