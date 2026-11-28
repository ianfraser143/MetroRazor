#nullable enable
using BlazorApp.Domain.Models.v1;

namespace BlazorApp.Application.Common.v1.Interfaces.Services
{
    public interface IFloorsService
    {
        List<Floors> Get();
        Floors? Get(string id);
        Floors Create(Floors floors);
        void Update(string id, Floors updatedFloors);
        void Delete(Floors floorsForDeletion);
        void Delete(string id);
    }
}

