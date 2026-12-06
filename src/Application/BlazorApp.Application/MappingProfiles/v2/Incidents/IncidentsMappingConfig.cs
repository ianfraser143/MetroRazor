using BlazorApp.Application.Models.v2;
using BlazorApp.Domain.Models.v2;
using Mapster;

namespace BlazorApp.Application.MappingProfiles.v2
{
    public class IncidentsMappingConfig : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            config.NewConfig<Incidents, IncidentsDto>()
                .Map(dst => dst.Id, src => src.Id)
;

            config.NewConfig<IncidentsDto, Incidents>()
                .Map(dst => dst.Id, src => src.Id)
                .IgnoreNonMapped(true);
        }
    }
}
