using BlazorApp.Web.Data.Models;
using LiteBus;

namespace BlazorApp.Api.Commands
{
    public class CreateAgencysCommand : ICommand
    {
        public Agencys Agencies { get; }
        public CreateAgencysCommand(Agencys agencies) => Agencies = agencies;
    }
}



