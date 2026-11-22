using BlazorApp.Web.Data.Models;
using LiteBus;

namespace BlazorApp.Application.Commands
{
    public class UpdateNimstypesCommand : ICommand
    {
        public Nimstypes Nimstypes { get; }
        public UpdateNimstypesCommand(Nimstypes nimstypes) => Nimstypes = nimstypes;
    }
}



