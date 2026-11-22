#nullable enable
using BlazorApp.Application.Common.Interfaces;
using BlazorApp.Application.Common.Interfaces.Services;
using BlazorApp.Web.Data.Models;
using MongoDB.Driver;

namespace BlazorApp.Application.Services
{
	public class NimscategorysService : INimscategorysService
	{
		private readonly IApplicationDbContext _context;

		public NimscategorysService(IApplicationDbContext context)
		{
			_context = context;
		}

		public List<Nimscategorys> Get()
		{
			return _context.Nimscategories.Find(FilterDefinition<Nimscategorys>.Empty).ToList();
		}

		public Nimscategorys? Get(string id)
		{
			return _context.Nimscategories.Find(x => x._id == id).FirstOrDefault();
		}

		public Nimscategorys Create(Nimscategorys nimscategories)
		{
			_context.Nimscategories.InsertOne(nimscategories);
			return nimscategories;
		}

		public void Update(string id, Nimscategorys updatedNimscategories)
		{
			_context.Nimscategories.ReplaceOne(x => x._id == id, updatedNimscategories);
		}

		public void Delete(Nimscategorys nimscategoriesForDeletion)
		{
			if (nimscategoriesForDeletion._id != null)
			{
				Delete(nimscategoriesForDeletion._id);
			}
		}

		public void Delete(string id)
		{
			_context.Nimscategories.DeleteOne(x => x._id == id);
		}
	}
}
