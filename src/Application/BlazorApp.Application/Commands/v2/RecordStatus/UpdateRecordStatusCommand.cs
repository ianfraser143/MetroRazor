using BlazorApp.Domain.Models.v2;
using LiteBus;

namespace BlazorApp.Application.Commands.v2
{
    public class UpdateRecordStatusCommand : ICommand
    {
        public RecordStatus RecordStatus { get; }
        public UpdateRecordStatusCommand(RecordStatus recordStatus) => RecordStatus = recordStatus;
    }
}