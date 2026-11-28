using BlazorApp.Application.Models.v1;
using BlazorApp.Domain.Models.v1;
using Mapster;

namespace BlazorApp.Application.MappingProfiles.v1
{
    public class BuildingsMappingConfig : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            // Map from domain model to DTO
            config.NewConfig<Buildings, BuildingsDto>()
                .Map(dst => dst.Id, src => src._id)
                .Map(dst => dst.BuildingTypes, src => src.BuildingTypes != null ? src.BuildingTypes._id : null);

            // Map from DTO to domain model (for create/update)
            config.NewConfig<BuildingsDto, Buildings>()
                .Map(dst => dst._id, src => src.Id)
                .Ignore(dst => dst.BuildingTypes!);
        }
    }
}
