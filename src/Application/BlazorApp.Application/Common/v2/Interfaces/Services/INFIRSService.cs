#nullable enable
using BlazorApp.Domain.Models.v2;

namespace BlazorApp.Application.Common.v2.Interfaces.Services
{
    public interface INFIRSService
    {
        List<NFIRS> Get();
        NFIRS? Get(string id);
        NFIRS Create(NFIRS nfirs);
        void Update(string id, NFIRS updatedNFIRS);
        void Delete(NFIRS nfirsForDeletion);
        void Delete(string id);
    }
}