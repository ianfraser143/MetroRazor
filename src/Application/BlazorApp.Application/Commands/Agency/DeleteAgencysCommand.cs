using LiteBus;

namespace BlazorApp.Application.Commands
{
    public class DeleteAgencysCommand : ICommand
    {
        public string Id { get; }
        public DeleteAgencysCommand(string id) => Id = id;
    }
}


