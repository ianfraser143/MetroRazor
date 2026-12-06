#nullable enable
using BlazorApp.Domain.Models.v2;

namespace BlazorApp.Application.Common.v2.Interfaces.Services
{
    public interface IRecordStatusService
    {
        List<RecordStatus> Get();
        RecordStatus? Get(string id);
        RecordStatus Create(RecordStatus recordStatus);
        void Update(string id, RecordStatus updatedRecordStatus);
        void Delete(RecordStatus recordStatusForDeletion);
        void Delete(string id);
    }
}