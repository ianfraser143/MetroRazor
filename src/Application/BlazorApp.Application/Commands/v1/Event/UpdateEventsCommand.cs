using BlazorApp.Domain.Models.v1;
using LiteBus;

namespace BlazorApp.Application.Commands.v1
{
    public class UpdateEventsCommand : ICommand
    {
        public Events Events { get; }
        public UpdateEventsCommand(Events events) => Events = events;
    }
}


