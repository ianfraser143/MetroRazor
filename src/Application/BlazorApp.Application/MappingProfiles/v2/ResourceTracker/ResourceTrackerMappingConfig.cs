using BlazorApp.Application.Models.v2;
using BlazorApp.Domain.Models.v2;
using Mapster;

namespace BlazorApp.Application.MappingProfiles.v2
{
    public class ResourceTrackerMappingConfig : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            config.NewConfig<ResourceTracker, ResourceTrackerDto>()
                .Map(dst => dst.Id, src => src.Id)
                .Map(dst => dst.SourceFacility_Id, src => src.SourceFacility)
                 .Map(dst => dst.DestinationStore_Id, src => src.DestinationStore)
                 .Map(dst => dst.Quantities_Id, src => src.Quantities)
                 .Map(dst => dst.Timestamps_Id, src => src.Timestamps);

            config.NewConfig<ResourceTrackerDto, ResourceTracker>()
                .Map(dst => dst.Id, src => src.Id)
                .IgnoreNonMapped(true);
        }
    }
}



