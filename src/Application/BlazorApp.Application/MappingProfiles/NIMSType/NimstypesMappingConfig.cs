using BlazorApp.Application.Models;
using BlazorApp.Web.Data.Models;
using Mapster;

namespace BlazorApp.Application.MappingProfiles
{
    public class NimstypesMappingConfig : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            // Map from domain model to DTO
            config.NewConfig<Nimstypes, NimstypesDto>()
                .Map(dst => dst.Id, src => src._id);

            // Map from DTO to domain model (for create/update)
            config.NewConfig<NimstypesDto, Nimstypes>()
                .Map(dst => dst._id, src => src.Id);
        }
    }
}
