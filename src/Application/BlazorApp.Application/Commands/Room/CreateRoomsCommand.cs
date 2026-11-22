using BlazorApp.Web.Data.Models;
using LiteBus;

namespace BlazorApp.Api.Commands
{
    public class CreateRoomsCommand : ICommand
    {
        public Rooms Rooms { get; }
        public CreateRoomsCommand(Rooms rooms) => Rooms = rooms;
    }
}


