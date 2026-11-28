#nullable enable
using BlazorApp.Domain.Models.v1;

namespace BlazorApp.Application.Common.v1.Interfaces.Services
{
    public interface IBuildingsService
    {
        List<Buildings> Get();
        Buildings? Get(string id);
        Buildings Create(Buildings buildings);
        void Update(string id, Buildings updatedBuildings);
        void Delete(Buildings buildingsForDeletion);
        void Delete(string id);
    }
}

