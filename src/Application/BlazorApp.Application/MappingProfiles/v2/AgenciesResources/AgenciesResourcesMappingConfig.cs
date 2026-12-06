using BlazorApp.Application.Models.v2;
using BlazorApp.Domain.Models.v2;
using Mapster;

namespace BlazorApp.Application.MappingProfiles.v2
{
    public class AgenciesResourcesMappingConfig : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            config.NewConfig<AgenciesResources, AgenciesResourcesDto>()
                .Map(dst => dst.Id, src => src.Id)
                .Map(dst => dst.InventoryItems, src => src.InventoryItems)
                 .Map(dst => dst.FieldResources, src => src.FieldResources);

            config.NewConfig<AgenciesResourcesDto, AgenciesResources>()
                .Map(dst => dst.Id, src => src.Id)
                .IgnoreNonMapped(true);
        }
    }
}
