using BlazorApp.Application.Models;
using BlazorApp.Web.Data.Models;
using Mapster;

namespace BlazorApp.Application.MappingProfiles
{
    public class RoomsMappingConfig : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            // Map from domain model to DTO
            config.NewConfig<Rooms, RoomsDto>()
                .Map(dst => dst.Id, src => src._id);

            // Map from DTO to domain model (for create/update)
            config.NewConfig<RoomsDto, Rooms>()
                .Map(dst => dst._id, src => src.Id);
        }
    }
}
