using BlazorApp.Web.Data.Models;
using LiteBus;

namespace BlazorApp.Application.Commands
{
    public class UpdateEventsCommand : ICommand
    {
        public Events Events { get; }
        public UpdateEventsCommand(Events events) => Events = events;
    }
}


