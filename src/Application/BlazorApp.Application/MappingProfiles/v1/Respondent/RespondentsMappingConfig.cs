using BlazorApp.Application.Models.v1;
using BlazorApp.Domain.Models.v1;
using Mapster;

namespace BlazorApp.Application.MappingProfiles.v1
{
    public class RespondentsMappingConfig : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            // Map from domain model to DTO
            config.NewConfig<Respondents, RespondentsDto>()
                .Map(dst => dst.Id, src => src._id);

            // Map from DTO to domain model (for create/update)
            config.NewConfig<RespondentsDto, Respondents>()
                .Map(dst => dst._id, src => src.Id);
        }
    }
}
