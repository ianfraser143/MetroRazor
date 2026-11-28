using BlazorApp.Domain.Models.v1;
using LiteBus;

namespace BlazorApp.Application.Commands.v1
{
    public class CreateAgencysCommand : ICommand
    {
        public Agencys Agencys { get; }
        public CreateAgencysCommand(Agencys agencys) => Agencys = agencys;
    }
}



