#nullable enable
using BlazorApp.Web.Data.Models;

namespace BlazorApp.Application.Common.Interfaces.Services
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
