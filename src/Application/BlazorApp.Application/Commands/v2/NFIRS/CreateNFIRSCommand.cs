using BlazorApp.Domain.Models.v2;
using LiteBus;

namespace BlazorApp.Application.Commands.v2
{
    public class CreateNFIRSCommand : ICommand
    {
        public NFIRS NFIRS { get; }
        public CreateNFIRSCommand(NFIRS nfirs) => NFIRS = nfirs;
    }
}