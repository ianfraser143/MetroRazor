using BlazorApp.Application.Models.v2;
using BlazorApp.Domain.Models.v2;
using Mapster;

namespace BlazorApp.Application.MappingProfiles.v2
{
    public class ActivitesMappingConfig : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            config.NewConfig<Activites, ActivitesDto>()
                .Map(dst => dst.Id, src => src.Id)
                .Map(dst => dst.reportedBy, src => src.reportedBy)
                 .Map(dst => dst.parentId, src => src.parentId)
                 .Map(dst => dst.caller_details, src => src.caller_details)
                 .Map(dst => dst.NFIRS, src => src.NFIRSIds);

            config.NewConfig<ActivitesDto, Activites>()
                .Map(dst => dst.Id, src => src.Id)
                .IgnoreNonMapped(true);
        }
    }
}
