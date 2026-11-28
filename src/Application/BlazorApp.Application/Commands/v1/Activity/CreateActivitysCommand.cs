using BlazorApp.Domain.Models.v1;
using LiteBus;

namespace BlazorApp.Application.Commands.v1
{
    public class CreateActivitysCommand : ICommand
    {
        public Activitys Activities { get; }
        public CreateActivitysCommand(Activitys activities) => Activities = activities;
    }
}



