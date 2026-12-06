using BlazorApp.Domain.Models.v2;
using LiteBus;

namespace BlazorApp.Application.Commands.v2
{
    public class UpdateResourceTrackerCommand : ICommand
    {
        public ResourceTracker ResourceTracker { get; }
        public UpdateResourceTrackerCommand(ResourceTracker resourceTracker) => ResourceTracker = resourceTracker;
    }
}