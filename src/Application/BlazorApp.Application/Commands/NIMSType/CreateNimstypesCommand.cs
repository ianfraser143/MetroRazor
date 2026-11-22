using BlazorApp.Web.Data.Models;
using LiteBus;

namespace BlazorApp.Api.Commands
{
    public class CreateNimstypesCommand : ICommand
    {
        public Nimstypes Nimstypes { get; }
        public CreateNimstypesCommand(Nimstypes nimstypes) => Nimstypes = nimstypes;
    }
}



