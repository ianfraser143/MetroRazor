using BlazorApp.Application.Models.v2;
using BlazorApp.Domain.Models.v2;
using Mapster;

namespace BlazorApp.Application.MappingProfiles.v2
{
    public class RecordStatusMappingConfig : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            config.NewConfig<RecordStatus, RecordStatusDto>()
                .Map(dst => dst.Id, src => src.Id)
                .Map(dst => dst.Theme, src => src.Theme)
                ;

            config.NewConfig<RecordStatusDto, RecordStatus>()
                .Map(dst => dst.Id, src => src.Id)
                .Ignore(dst => dst.Theme!)
                .IgnoreNonMapped(true);
        }
    }
}
