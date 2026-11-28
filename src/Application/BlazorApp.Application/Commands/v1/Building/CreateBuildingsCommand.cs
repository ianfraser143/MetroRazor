using BlazorApp.Domain.Models.v1;
using LiteBus;

namespace BlazorApp.Application.Commands.v1
{
    public class CreateBuildingsCommand : ICommand
    {
        public Buildings Buildings { get; }
        public CreateBuildingsCommand(Buildings buildings) => Buildings = buildings;
    }
}


