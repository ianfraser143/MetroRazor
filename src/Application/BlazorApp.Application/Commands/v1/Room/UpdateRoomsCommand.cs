using BlazorApp.Domain.Models.v1;
using LiteBus;

namespace BlazorApp.Application.Commands.v1
{
    public class UpdateRoomsCommand : ICommand
    {
        public Rooms Rooms { get; }
        public UpdateRoomsCommand(Rooms rooms) => Rooms = rooms;
    }
}


