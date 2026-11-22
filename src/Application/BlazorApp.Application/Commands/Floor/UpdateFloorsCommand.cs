using BlazorApp.Web.Data.Models;
using LiteBus;

namespace BlazorApp.Application.Commands
{
    public class UpdateFloorsCommand : ICommand
    {
        public Floors Floors { get; }
        public UpdateFloorsCommand(Floors floors) => Floors = floors;
    }
}


