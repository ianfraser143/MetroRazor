using BlazorApp.Application.Models.v2;
using BlazorApp.Domain.Models.v2;
using Mapster;

namespace BlazorApp.Application.MappingProfiles.v2
{
    public class StatusTrackerMappingConfig : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            config.NewConfig<StatusTracker, StatusTrackerDto>()
                .Map(dst => dst.Id, src => src.Id);

            config.NewConfig<StatusTrackerDto, StatusTracker>()
                .Map(dst => dst.Id, src => src.Id)
                .IgnoreNonMapped(true);
        }
    }
}
