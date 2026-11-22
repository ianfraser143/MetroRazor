using BlazorApp.Web.Data.Models;
using LiteBus;

namespace BlazorApp.Api.Commands
{
    public class CreateSuitesCommand : ICommand
    {
        public Suites Suites { get; }
        public CreateSuitesCommand(Suites suites) => Suites = suites;
    }
}



