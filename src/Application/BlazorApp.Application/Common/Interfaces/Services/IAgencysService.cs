#nullable enable
using BlazorApp.Web.Data.Models;

namespace BlazorApp.Application.Common.Interfaces.Services
{
	public interface IAgencysService
	{
		List<Agencys> Get();
		Agencys? Get(string id);
		Agencys Create(Agencys agencies);
		void Update(string id, Agencys updatedAgencies);
		void Delete(Agencys agenciesForDeletion);
		void Delete(string id);
	}
}
