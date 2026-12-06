#nullable enable
using BlazorApp.Domain.Models.v2;

namespace BlazorApp.Application.Common.v2.Interfaces.Services
{
    public interface IIncidentsService
    {
        List<Incidents> Get();
        Incidents? Get(string id);
        Incidents Create(Incidents incidents);
        void Update(string id, Incidents updatedIncidents);
        void Delete(Incidents incidentsForDeletion);
        void Delete(string id);
    }
}