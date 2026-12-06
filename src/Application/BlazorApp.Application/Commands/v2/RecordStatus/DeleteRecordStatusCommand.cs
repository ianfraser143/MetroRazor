using LiteBus;

namespace BlazorApp.Application.Commands.v2
{
    public class DeleteRecordStatusCommand : ICommand
    {
        public string Id { get; }
        public DeleteRecordStatusCommand(string id) => Id = id;
    }
}