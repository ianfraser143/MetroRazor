using LiteBus;

namespace BlazorApp.Application.Commands
{
    public class DeleteNimscategorysCommand : ICommand
    {
        public string Id { get; }
        public DeleteNimscategorysCommand(string id) => Id = id;
    }
}


