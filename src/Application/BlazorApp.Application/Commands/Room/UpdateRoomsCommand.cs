using BlazorApp.Web.Data.Models;
using LiteBus;

namespace BlazorApp.Application.Commands
{
    public class UpdateRoomsCommand : ICommand
    {
        public Rooms Rooms { get; }
        public UpdateRoomsCommand(Rooms rooms) => Rooms = rooms;
    }
}


