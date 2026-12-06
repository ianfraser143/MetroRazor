using BlazorApp.Domain.Models.v2;
using LiteBus;

namespace BlazorApp.Application.Commands.v2
{
    public class CreateFloorsCommand : ICommand
    {
        public Floors Floors { get; }
        public CreateFloorsCommand(Floors floors) => Floors = floors;
    }
}