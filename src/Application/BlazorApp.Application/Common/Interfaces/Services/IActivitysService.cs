#nullable enable
using BlazorApp.Web.Data.Models;

namespace BlazorApp.Application.Common.Interfaces.Services
{
	public interface IActivitysService
	{
		List<Activitys> Get();
		Activitys? Get(string id);
		Activitys Create(Activitys activities);
		void Update(string id, Activitys updatedActivities);
		void Delete(Activitys activitiesForDeletion);
		void Delete(string id);
	}
}
