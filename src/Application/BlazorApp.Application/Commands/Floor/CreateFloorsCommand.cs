using BlazorApp.Web.Data.Models;
using LiteBus;

namespace BlazorApp.Api.Commands
{
    public class CreateFloorsCommand : ICommand
    {
        public Floors Floors { get; }
        public CreateFloorsCommand(Floors floors) => Floors = floors;
    }
}


