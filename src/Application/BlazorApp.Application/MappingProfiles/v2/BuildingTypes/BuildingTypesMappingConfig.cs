using BlazorApp.Application.Models.v2;
using BlazorApp.Domain.Models.v2;
using Mapster;

namespace BlazorApp.Application.MappingProfiles.v2
{
    public class BuildingTypesMappingConfig : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            config.NewConfig<BuildingTypes, BuildingTypesDto>()
                .Map(dst => dst.Id, src => src.Id)
;

            config.NewConfig<BuildingTypesDto, BuildingTypes>()
                .Map(dst => dst.Id, src => src.Id)
                .IgnoreNonMapped(true);
        }
    }
}
