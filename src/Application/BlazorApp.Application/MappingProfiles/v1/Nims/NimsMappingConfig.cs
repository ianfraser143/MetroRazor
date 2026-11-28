using BlazorApp.Application.Models.v1;
using BlazorApp.Domain.Models.v1;
using Mapster;

namespace BlazorApp.Application.MappingProfiles.v1
{
    public class NimsMappingConfig : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            // Map from domain model to DTO
            config.NewConfig<Nims, NimsDto>()
                .Map(dst => dst.Id, src => src._id)
                .Map(dst => dst.CategoryId, src => src.NIMSCategories != null ? src.NIMSCategories._id : null)
                .Map(dst => dst.TypeId, src => src.NIMSTypes != null ? src.NIMSTypes._id : null)
                .Map(dst => dst.BranchId, src => src.Branches != null ? src.Branches._id : null);

            // Map from DTO to domain model (for create/update)
            config.NewConfig<NimsDto, Nims>()
                .Map(dst => dst._id, src => src.Id)
                .Ignore(dst => dst.NIMSCategories!)
                .Ignore(dst => dst.NIMSTypes!)
                .Ignore(dst => dst.Branches!);
        }
    }
}


