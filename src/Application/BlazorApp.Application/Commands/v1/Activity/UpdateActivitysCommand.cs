using BlazorApp.Domain.Models.v1;
using LiteBus;

namespace BlazorApp.Application.Commands.v1
{
    public class UpdateActivitysCommand : ICommand
    {
        public Activitys Activities { get; }
        public UpdateActivitysCommand(Activitys activities) => Activities = activities;
    }
}



