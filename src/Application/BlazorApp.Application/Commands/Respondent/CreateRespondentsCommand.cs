using BlazorApp.Web.Data.Models;
using LiteBus;

namespace BlazorApp.Api.Commands
{
    public class CreateRespondentsCommand : ICommand
    {
        public Respondents Respondents { get; }
        public CreateRespondentsCommand(Respondents respondents) => Respondents = respondents;
    }
}


