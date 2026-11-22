using BlazorApp.Web.Data.Models;
using LiteBus;

namespace BlazorApp.Application.Commands
{
    public class UpdateSuitesCommand : ICommand
    {
        public Suites Suites { get; }
        public UpdateSuitesCommand(Suites suites) => Suites = suites;
    }
}



