using BlazorApp.Web.Data.Models;
using LiteBus;

namespace BlazorApp.Application.Commands
{
    public class UpdateBranchsCommand : ICommand
    {
        public Branchs Branches { get; }
        public UpdateBranchsCommand(Branchs branches) => Branches = branches;
    }
}



