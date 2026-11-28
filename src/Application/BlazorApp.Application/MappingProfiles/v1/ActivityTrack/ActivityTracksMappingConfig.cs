using BlazorApp.Application.Models.v1;
using BlazorApp.Domain.Models.v1;
using Mapster;

namespace BlazorApp.Application.MappingProfiles.v1
{
    public class ActivityTracksMappingConfig : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            // Map from domain model to DTO
            config.NewConfig<ActivityTracks, ActivityTracksDto>()
                .Map(dst => dst.Id, src => src._id)
                .Map(dst => dst.Suites, src => src.Suites != null ? src.Suites._id : null);

            // Map from DTO to domain model (for create/update)
            config.NewConfig<ActivityTracksDto, ActivityTracks>()
                .Map(dst => dst._id, src => src.Id)
                .Ignore(dst => dst.Suites!);
        }
    }
}
