#nullable enable
using BlazorApp.Application.Common.v2.Interfaces;
using BlazorApp.Application.Common.v2.Interfaces.Services;
using BlazorApp.Domain.Models.v2;
using MongoDB.Driver;

namespace BlazorApp.Application.Services.v2
{
    public class RoomsService : IRoomsService
    {
        private readonly IApplicationDbContext _context;

        public RoomsService(IApplicationDbContext context)
        {
            _context = context;
        }

        public List<Rooms> Get()
        {
            return _context.Rooms.Find(FilterDefinition<Rooms>.Empty).ToList();
        }

        public Rooms? Get(string id)
        {
            return _context.Rooms.Find(x => x.Id == id).FirstOrDefault();
        }

        public Rooms Create(Rooms rooms)
        {
            _context.Rooms.InsertOne(rooms);
            return rooms;
        }

        public void Update(string id, Rooms updatedRooms)
        {
            _context.Rooms.ReplaceOne(x => x.Id == id, updatedRooms);
        }

        public void Delete(Rooms roomsForDeletion)
        {
            if (roomsForDeletion.Id != null)
            {
                Delete(roomsForDeletion.Id);
            }
        }

        public void Delete(string id)
        {
            _context.Rooms.DeleteOne(x => x.Id == id);
        }
    }
}