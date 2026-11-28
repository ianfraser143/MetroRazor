using BlazorApp.Domain.Models.v1;
using LiteBus;

namespace BlazorApp.Application.Commands.v1
{
    public class CreateRespondentsCommand : ICommand
    {
        public Respondents Respondents { get; }
        public CreateRespondentsCommand(Respondents respondents) => Respondents = respondents;
    }
}


