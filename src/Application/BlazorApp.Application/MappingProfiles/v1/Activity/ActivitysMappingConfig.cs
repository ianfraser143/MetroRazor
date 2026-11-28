using BlazorApp.Application.Models.v1;
using BlazorApp.Domain.Models.v1;
using Mapster;

namespace BlazorApp.Application.MappingProfiles.v1
{
    public class ActivitysMappingConfig : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            // Map from domain model to DTO
            config.NewConfig<Activitys, ActivitysDto>()
                .Map(dst => dst.Id, src => src._id)
                .Map(dst => dst.Agencys, src => src.Agencys != null ? src.Agencys._id : null)
                .Map(dst => dst.StatusOptions, src => src.StatusOptions != null ? src.StatusOptions._id : null);


            // Map from DTO to domain model (for create/update)
            config.NewConfig<ActivitysDto, Activitys>()
                .Map(dst => dst._id, src => src.Id)
                .Ignore(dst => dst.Agencys!)
                .Ignore(dst => dst.StatusOptions!);
        }
    }
}
