using LiteBus;

namespace BlazorApp.Application.Commands.v2
{
    public class DeleteNFIRSCommand : ICommand
    {
        public string Id { get; }
        public DeleteNFIRSCommand(string id) => Id = id;
    }
}