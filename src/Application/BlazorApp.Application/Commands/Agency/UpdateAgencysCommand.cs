using BlazorApp.Web.Data.Models;
using LiteBus;

namespace BlazorApp.Application.Commands
{
    public class UpdateAgencysCommand : ICommand
    {
        public Agencys Agencies { get; }
        public UpdateAgencysCommand(Agencys agencies) => Agencies = agencies;
    }
}



