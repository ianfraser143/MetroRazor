using BlazorApp.Web.Data.Models;
using LiteBus;

namespace BlazorApp.Application.Commands
{
    public class UpdateActivitysCommand : ICommand
    {
        public Activitys Activities { get; }
        public UpdateActivitysCommand(Activitys activities) => Activities = activities;
    }
}



