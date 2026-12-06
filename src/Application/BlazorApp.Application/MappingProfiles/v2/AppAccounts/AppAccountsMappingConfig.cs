using BlazorApp.Application.Models.v2;
using BlazorApp.Domain.Models.v2;
using Mapster;

namespace BlazorApp.Application.MappingProfiles.v2
{
    public class AppAccountsMappingConfig : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            config.NewConfig<AppAccounts, AppAccountsDto>()
                .Map(dst => dst.Id, src => src.Id)
                .Map(dst => dst.agencies_Id, src => src.Agencies);

            config.NewConfig<AppAccountsDto, AppAccounts>()
                .Map(dst => dst.Id, src => src.Id)
                .Map(dst => dst.Agencies, src => src.agencies_Id)
                .IgnoreNonMapped(true);
        }
    }
}
