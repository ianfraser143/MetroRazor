using BlazorApp.Domain.Models.v1;
using LiteBus;

namespace BlazorApp.Application.Commands.v1
{
    public class UpdateBranchsCommand : ICommand
    {
        public Branchs Branches { get; }
        public UpdateBranchsCommand(Branchs branches) => Branches = branches;
    }
}



