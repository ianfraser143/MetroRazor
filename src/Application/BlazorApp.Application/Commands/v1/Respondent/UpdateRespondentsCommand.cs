using BlazorApp.Domain.Models.v1;
using LiteBus;

namespace BlazorApp.Application.Commands.v1
{
    public class UpdateRespondentsCommand : ICommand
    {
        public Respondents Respondents { get; }
        public UpdateRespondentsCommand(Respondents respondents) => Respondents = respondents;
    }
}


