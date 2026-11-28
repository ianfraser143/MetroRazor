using BlazorApp.Domain.Models.v1;
using LiteBus;

namespace BlazorApp.Application.Commands.v1
{
    public class UpdateNimstypesCommand : ICommand
    {
        public Nimstypes Nimstypes { get; }
        public UpdateNimstypesCommand(Nimstypes nimstypes) => Nimstypes = nimstypes;
    }
}



