using BlazorApp.Application.Models.v2;
using BlazorApp.Domain.Models.v2;
using Mapster;

namespace BlazorApp.Application.MappingProfiles.v2
{
    public class AreaStatusMappingConfig : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            config.NewConfig<AreaStatus, AreaStatusDto>()
                .Map(dst => dst.Id, src => src.Id)
                .Map(dst => dst.Theme, src => src.Theme);

            config.NewConfig<AreaStatusDto, AreaStatus>()
                .Map(dst => dst.Id, src => src.Id)
                .IgnoreNonMapped(true);
        }
    }
}
