using BlazorApp.Domain.Models.v2;
using LiteBus;

namespace BlazorApp.Application.Commands.v2
{
    public class UpdateStatusTrackerCommand : ICommand
    {
        public StatusTracker StatusTracker { get; }
        public UpdateStatusTrackerCommand(StatusTracker statusTracker) => StatusTracker = statusTracker;
    }
}