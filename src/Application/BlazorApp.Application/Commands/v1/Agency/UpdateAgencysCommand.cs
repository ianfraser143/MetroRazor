using BlazorApp.Domain.Models.v1;
using LiteBus;

namespace BlazorApp.Application.Commands.v1
{
    public class UpdateAgencysCommand : ICommand
    {
        public Agencys Agencys { get; }
        public UpdateAgencysCommand(Agencys agencys) => Agencys = agencys;
    }
}



