using BlazorApp.Domain.Models.v1;
using LiteBus;

namespace BlazorApp.Application.Commands.v1
{
    public class CreateBranchsCommand : ICommand
    {
        public Branchs Branches { get; }
        public CreateBranchsCommand(Branchs branches) => Branches = branches;
    }
}



