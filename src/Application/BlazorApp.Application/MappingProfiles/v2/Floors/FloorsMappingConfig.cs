using BlazorApp.Application.Models.v2;
using BlazorApp.Domain.Models.v2;
using Mapster;

namespace BlazorApp.Application.MappingProfiles.v2
{
    public class FloorsMappingConfig : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            config.NewConfig<Floors, FloorsDto>()
                .Map(dst => dst.Id, src => src.Id)
;

            config.NewConfig<FloorsDto, Floors>()
                .Map(dst => dst.Id, src => src.Id)
                .IgnoreNonMapped(true);
        }
    }
}
