using BlazorApp.Domain.Models.v2;
using LiteBus;

namespace BlazorApp.Application.Commands.v2
{
    public class CreateStatusTrackerCommand : ICommand
    {
        public StatusTracker StatusTracker { get; }
        public CreateStatusTrackerCommand(StatusTracker statusTracker) => StatusTracker = statusTracker;
    }
}