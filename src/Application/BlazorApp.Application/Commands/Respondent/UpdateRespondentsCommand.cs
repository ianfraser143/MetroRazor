using BlazorApp.Web.Data.Models;
using LiteBus;

namespace BlazorApp.Application.Commands
{
    public class UpdateRespondentsCommand : ICommand
    {
        public Respondents Respondents { get; }
        public UpdateRespondentsCommand(Respondents respondents) => Respondents = respondents;
    }
}


