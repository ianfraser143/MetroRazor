using BlazorApp.Domain.Models.v1;
using LiteBus;

namespace BlazorApp.Application.Commands.v1
{
    public class CreateNimstypesCommand : ICommand
    {
        public Nimstypes Nimstypes { get; }
        public CreateNimstypesCommand(Nimstypes nimstypes) => Nimstypes = nimstypes;
    }
}



