using BlazorApp.Application.Models.v2;
using BlazorApp.Domain.Models.v2;
using Mapster;

namespace BlazorApp.Application.MappingProfiles.v2
{
    public class DispatchMappingConfig : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            config.NewConfig<Dispatch, DispatchDto>()
                .Map(dst => dst.Id, src => src.Id)
                .Map(dst => dst.location, src => src.location)
                 .Map(dst => dst.caller_details, src => src.caller_details);

            config.NewConfig<DispatchDto, Dispatch>()
                .Map(dst => dst.Id, src => src.Id)
                .IgnoreNonMapped(true);
        }
    }
}
