using LiteBus;

namespace BlazorApp.Application.Commands.v1
{
    public class DeleteAgencysCommand : ICommand
    {
        public string Id { get; }
        public DeleteAgencysCommand(string id) => Id = id;
    }
}


