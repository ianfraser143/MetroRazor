using BlazorApp.Application.Models.v2;
using BlazorApp.Domain.Models.v2;
using Mapster;

namespace BlazorApp.Application.MappingProfiles.v2
{
    public class AgenciesMappingConfig : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            config.NewConfig<Agencies, AgenciesDto>()
                .Map(dst => dst.Id, src => src.Id)
                .Map(dst => dst.agencies, src => src.agencies);

            config.NewConfig<AgenciesDto, Agencies>()
                .Map(dst => dst.Id, src => src.Id)
                .IgnoreNonMapped(true);
        }
    }
}
