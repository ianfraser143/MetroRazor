#nullable enable
using BlazorApp.Application.Common.Interfaces;
using BlazorApp.Application.Common.Interfaces.Services;
using BlazorApp.Web.Data.Models;
using MongoDB.Driver;

namespace BlazorApp.Application.Services
{
	public class BranchsService : IBranchsService
	{
		private readonly IApplicationDbContext _context;

		public BranchsService(IApplicationDbContext context)
		{
			_context = context;
		}

		public List<Branchs> Get()
		{
			return _context.Branches.Find(FilterDefinition<Branchs>.Empty).ToList();
		}

		public Branchs? Get(string id)
		{
			return _context.Branches.Find(x => x._id == id).FirstOrDefault();
		}

		public Branchs Create(Branchs branches)
		{
			_context.Branches.InsertOne(branches);
			return branches;
		}

		public void Update(string id, Branchs updatedBranches)
		{
			_context.Branches.ReplaceOne(x => x._id == id, updatedBranches);
		}

		public void Delete(Branchs branchesForDeletion)
		{
			if (branchesForDeletion._id != null)
			{
				Delete(branchesForDeletion._id);
			}
		}

		public void Delete(string id)
		{
			_context.Branches.DeleteOne(x => x._id == id);
		}
	}
}
