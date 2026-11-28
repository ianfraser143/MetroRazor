using BlazorApp.Domain.Models.v1;
using LiteBus;

namespace BlazorApp.Application.Commands.v1
{
    public class CreateRoomsCommand : ICommand
    {
        public Rooms Rooms { get; }
        public CreateRoomsCommand(Rooms rooms) => Rooms = rooms;
    }
}


