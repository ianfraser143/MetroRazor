using BlazorApp.Domain.Models.v1;
using LiteBus;

namespace BlazorApp.Application.Commands.v1
{
    public class CreateNimsCommand : ICommand
    {
        public Nims Nims { get; }
        public CreateNimsCommand(Nims nims) => Nims = nims;
    }
}


