using BlazorApp.Domain.Models.v1;
using LiteBus;

namespace BlazorApp.Application.Commands.v1
{
    public class CreateEventsCommand : ICommand
    {
        public Events Events { get; }
        public CreateEventsCommand(Events events) => Events = events;
    }
}


