using BlazorApp.Domain.Models.v1;
using LiteBus;

namespace BlazorApp.Application.Commands.v1
{
    public class UpdateFloorsCommand : ICommand
    {
        public Floors Floors { get; }
        public UpdateFloorsCommand(Floors floors) => Floors = floors;
    }
}


