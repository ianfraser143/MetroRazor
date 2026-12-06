using BlazorApp.Domain.Models.v2;
using LiteBus;

namespace BlazorApp.Application.Commands.v2
{
    public class CreateBuildingsCommand : ICommand
    {
        public Buildings Buildings { get; }
        public CreateBuildingsCommand(Buildings buildings) => Buildings = buildings;
    }
}