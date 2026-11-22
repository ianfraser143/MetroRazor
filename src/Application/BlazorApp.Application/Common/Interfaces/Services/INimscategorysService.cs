#nullable enable
using BlazorApp.Web.Data.Models;

namespace BlazorApp.Application.Common.Interfaces.Services
{
	public interface INimscategorysService
	{
		List<Nimscategorys> Get();
		Nimscategorys? Get(string id);
		Nimscategorys Create(Nimscategorys nimscategories);
		void Update(string id, Nimscategorys updatedNimscategories);
		void Delete(Nimscategorys nimscategoriesForDeletion);
		void Delete(string id);
	}
}
