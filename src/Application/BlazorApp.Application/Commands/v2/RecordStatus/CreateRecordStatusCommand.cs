using BlazorApp.Domain.Models.v2;
using LiteBus;

namespace BlazorApp.Application.Commands.v2
{
    public class CreateRecordStatusCommand : ICommand
    {
        public RecordStatus RecordStatus { get; }
        public CreateRecordStatusCommand(RecordStatus recordStatus) => RecordStatus = recordStatus;
    }
}