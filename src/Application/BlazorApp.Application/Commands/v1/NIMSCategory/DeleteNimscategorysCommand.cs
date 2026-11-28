using LiteBus;

namespace BlazorApp.Application.Commands.v1
{
    public class DeleteNimscategorysCommand : ICommand
    {
        public string Id { get; }
        public DeleteNimscategorysCommand(string id) => Id = id;
    }
}


