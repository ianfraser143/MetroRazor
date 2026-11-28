using BlazorApp.Domain.Models.v1;
using LiteBus;

namespace BlazorApp.Application.Commands.v1
{
    public class CreateSuitesCommand : ICommand
    {
        public Suites Suites { get; }
        public CreateSuitesCommand(Suites suites) => Suites = suites;
    }
}



