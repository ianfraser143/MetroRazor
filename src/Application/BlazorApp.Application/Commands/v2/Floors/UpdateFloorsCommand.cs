using BlazorApp.Domain.Models.v2;
using LiteBus;

namespace BlazorApp.Application.Commands.v2
{
    public class UpdateFloorsCommand : ICommand
    {
        public Floors Floors { get; }
        public UpdateFloorsCommand(Floors floors) => Floors = floors;
    }
}