using BlazorApp.Domain.Models.v1;
using LiteBus;

namespace BlazorApp.Application.Commands.v1
{
    public class CreateFloorsCommand : ICommand
    {
        public Floors Floors { get; }
        public CreateFloorsCommand(Floors floors) => Floors = floors;
    }
}


