#nullable enable
using BlazorApp.Domain.Models.v2;

namespace BlazorApp.Application.Common.v2.Interfaces.Services
{
    public interface IAreaStatusService
    {
        List<AreaStatus> Get();
        AreaStatus? Get(string id);
        AreaStatus Create(AreaStatus areaStatus);
        void Update(string id, AreaStatus updatedAreaStatus);
        void Delete(AreaStatus areaStatusForDeletion);
        void Delete(string id);
    }
}