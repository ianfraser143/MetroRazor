#nullable enable
using BlazorApp.Domain.Models.v1;

namespace BlazorApp.Application.Common.v1.Interfaces.Services
{
    public interface IEventsService
    {
        List<Events> Get();
        Events? Get(string id);
        Events Create(Events events);
        void Update(string id, Events updatedEvents);
        void Delete(Events eventsForDeletion);
        void Delete(string id);
    }
}

