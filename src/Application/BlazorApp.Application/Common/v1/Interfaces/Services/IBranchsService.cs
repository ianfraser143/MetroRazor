#nullable enable
using BlazorApp.Domain.Models.v1;

namespace BlazorApp.Application.Common.v1.Interfaces.Services
{
    public interface IBranchsService
    {
        List<Branchs> Get();
        Branchs? Get(string id);
        Branchs Create(Branchs branches);
        void Update(string id, Branchs updatedBranches);
        void Delete(Branchs branchesForDeletion);
        void Delete(string id);
    }
}
