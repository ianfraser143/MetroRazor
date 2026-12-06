#nullable enable
using BlazorApp.Domain.Models.v2;

namespace BlazorApp.Application.Common.v2.Interfaces.Services
{
    public interface IDispatchService
    {
        List<Dispatch> Get();
        Dispatch? Get(string id);
        Dispatch Create(Dispatch dispatch);
        void Update(string id, Dispatch updatedDispatch);
        void Delete(Dispatch dispatchForDeletion);
        void Delete(string id);
    }
}