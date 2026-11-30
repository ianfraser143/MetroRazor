
using BlazorApp.Application.Models.v1;
using BlazorApp.Domain.Models.v1;
using Mapster;

namespace BlazorApp.Application.MappingProfiles.v2
{
    public class EventsMappingConfig : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            // Map from domain model to DTO
            config.NewConfig<Events, EventsDto>()
                .Map(dst => dst.Id, src => src._id);

            // Map from DTO to domain model (for create/update)
            config.NewConfig<EventsDto, Events>()
                .Map(dst => dst._id, src => src.Id);
        }
    }
}
