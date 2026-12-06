#nullable enable
using BlazorApp.Domain.Models.v2;

namespace BlazorApp.Application.Common.v2.Interfaces.Services
{
    public interface IRoomsService
    {
        List<Rooms> Get();
        Rooms? Get(string id);
        Rooms Create(Rooms rooms);
        void Update(string id, Rooms updatedRooms);
        void Delete(Rooms roomsForDeletion);
        void Delete(string id);
    }
}