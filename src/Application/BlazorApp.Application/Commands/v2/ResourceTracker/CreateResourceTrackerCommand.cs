using BlazorApp.Domain.Models.v2;
using LiteBus;

namespace BlazorApp.Application.Commands.v2
{
    public class CreateResourceTrackerCommand : ICommand
    {
        public ResourceTracker ResourceTracker { get; }
        public CreateResourceTrackerCommand(ResourceTracker resourceTracker) => ResourceTracker = resourceTracker;
    }
}