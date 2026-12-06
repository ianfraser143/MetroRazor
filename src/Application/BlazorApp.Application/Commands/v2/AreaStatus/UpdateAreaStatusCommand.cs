using BlazorApp.Domain.Models.v2;
using LiteBus;

namespace BlazorApp.Application.Commands.v2
{
    public class UpdateAreaStatusCommand : ICommand
    {
        public AreaStatus AreaStatus { get; }
        public UpdateAreaStatusCommand(AreaStatus areaStatus) => AreaStatus = areaStatus;
    }
}