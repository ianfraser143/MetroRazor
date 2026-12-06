using BlazorApp.Domain.Models.v2;
using LiteBus;

namespace BlazorApp.Application.Commands.v2
{
    public class UpdateNFIRSCommand : ICommand
    {
        public NFIRS NFIRS { get; }
        public UpdateNFIRSCommand(NFIRS nfirs) => NFIRS = nfirs;
    }
}