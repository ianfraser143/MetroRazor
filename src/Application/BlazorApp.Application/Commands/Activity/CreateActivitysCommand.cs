using BlazorApp.Web.Data.Models;
using LiteBus;

namespace BlazorApp.Application.Commands
{
    public class CreateActivitysCommand : ICommand
    {
        public Activitys Activities { get; }
        public CreateActivitysCommand(Activitys activities) => Activities = activities;
    }
}



