using BlazorApp.Application.Models;
using BlazorApp.Web.Data.Models;
using Mapster;

namespace BlazorApp.Application.MappingProfiles
{
    public class BuildingTypesMappingConfig : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            // Map from domain model to DTO
            config.NewConfig<BuildingTypes, BuildingTypesDto>()
                .Map(dst => dst.Id, src => src._id);

            // Map from DTO to domain model (for create/update)
            config.NewConfig<BuildingTypesDto, BuildingTypes>()
                .Map(dst => dst._id, src => src.Id);
        }
    }
}
