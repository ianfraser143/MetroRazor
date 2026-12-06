using BlazorApp.Application.Models.v2;
using BlazorApp.Domain.Models.v2;
using Mapster;

namespace BlazorApp.Application.MappingProfiles.v2
{
    public class NFIRSMappingConfig : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            config.NewConfig<NFIRS, NFIRSDto>()
                .Map(dst => dst.Id, src => src.Id)
                .Map(dst => dst.series, src => src.series);

            config.NewConfig<NFIRSDto, NFIRS>()
                .Map(dst => dst.Id, src => src.Id)
                .Ignore(dst => dst.series!)
                .IgnoreNonMapped(true);
        }
    }
}
