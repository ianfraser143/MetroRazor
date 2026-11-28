using BlazorApp.Application.Models.v1;
using BlazorApp.Domain.Models.v1;
using Mapster;

namespace BlazorApp.Application.MappingProfiles.v1
{
    public class AgencysMappingConfig : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            // Map from domain model to DTO
            config.NewConfig<Agencys, AgencysDto>()
                .Map(dst => dst.Id, src => src._id)
                .Map(dst => dst.Branchs, src => src.Branchs != null ? src.Branchs._id : null); ;

            // Map from DTO to domain model (for create/update)
            config.NewConfig<AgencysDto, Agencys>()
                .Map(dst => dst._id, src => src.Id)
                .Ignore(dst => dst.Branchs!);
        }
    }
}
