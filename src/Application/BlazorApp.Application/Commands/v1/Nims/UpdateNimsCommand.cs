using BlazorApp.Domain.Models.v1;
using LiteBus;

namespace BlazorApp.Application.Commands.v1
{
    public class UpdateNimsCommand : ICommand
    {
        public Nims Nims { get; }
        public UpdateNimsCommand(Nims nims) => Nims = nims;
    }
}


