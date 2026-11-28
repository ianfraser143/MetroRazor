using BlazorApp.Domain.Models.v1;
using LiteBus;

namespace BlazorApp.Application.Commands.v1
{
    public class UpdateSuitesCommand : ICommand
    {
        public Suites Suites { get; }
        public UpdateSuitesCommand(Suites suites) => Suites = suites;
    }
}



