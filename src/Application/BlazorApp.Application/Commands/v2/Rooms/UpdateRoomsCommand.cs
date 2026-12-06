using BlazorApp.Domain.Models.v2;
using LiteBus;

namespace BlazorApp.Application.Commands.v2
{
    public class UpdateRoomsCommand : ICommand
    {
        public Rooms Rooms { get; }
        public UpdateRoomsCommand(Rooms rooms) => Rooms = rooms;
    }
}