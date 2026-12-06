using BlazorApp.Domain.Models.v2;
using LiteBus;

namespace BlazorApp.Application.Commands.v2
{
    public class CreateAreaStatusCommand : ICommand
    {
        public AreaStatus AreaStatus { get; }
        public CreateAreaStatusCommand(AreaStatus areaStatus) => AreaStatus = areaStatus;
    }
}