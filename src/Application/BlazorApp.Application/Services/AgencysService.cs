#nullable enable
using BlazorApp.Application.Common.Interfaces;
using BlazorApp.Application.Common.Interfaces.Services;
using BlazorApp.Web.Data.Models;
using MongoDB.Driver;

namespace BlazorApp.Application.Services
{
	public class AgencysService : IAgencysService
	{
		private readonly IApplicationDbContext _context;

		public AgencysService(IApplicationDbContext context)
		{
			_context = context;
		}

		public List<Agencys> Get()
		{
			return _context.Agencies.Find(FilterDefinition<Agencys>.Empty).ToList();
		}

		public Agencys? Get(string id)
		{
			return _context.Agencies.Find(x => x._id == id).FirstOrDefault();
		}

		public Agencys Create(Agencys agencies)
		{
			_context.Agencies.InsertOne(agencies);
			return agencies;
		}

		public void Update(string id, Agencys updatedAgencies)
		{
			_context.Agencies.ReplaceOne(x => x._id == id, updatedAgencies);
		}

		public void Delete(Agencys agenciesForDeletion)
		{
			if (agenciesForDeletion._id != null)
			{
				Delete(agenciesForDeletion._id);
			}
		}

		public void Delete(string id)
		{
			_context.Agencies.DeleteOne(x => x._id == id);
		}
	}
}
