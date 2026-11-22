using BlazorApp.Web.Data.Models;
using LiteBus;

namespace BlazorApp.Api.Commands
{
    public class CreateBranchsCommand : ICommand
    {
        public Branchs Branches { get; }
        public CreateBranchsCommand(Branchs branches) => Branches = branches;
    }
}



