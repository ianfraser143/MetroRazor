using BlazorApp.Web.Data.Models;
using LiteBus;

namespace BlazorApp.Api.Commands
{
    public class CreateEventsCommand : ICommand
    {
        public Events Events { get; }
        public CreateEventsCommand(Events events) => Events = events;
    }
}


