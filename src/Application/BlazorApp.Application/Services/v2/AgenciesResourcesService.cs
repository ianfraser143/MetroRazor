#nullable enable
using BlazorApp.Application.Common.v2.Interfaces;
using BlazorApp.Application.Common.v2.Interfaces.Services;
using BlazorApp.Domain.Models.v2;
using MongoDB.Driver;

namespace BlazorApp.Application.Services.v2
{
    public class AgenciesResourcesService : IAgenciesResourcesService
    {
        private readonly IApplicationDbContext _context;

        public AgenciesResourcesService(IApplicationDbContext context)
        {
            _context = context;
        }

        public List<AgenciesResources> Get()
        {
            return _context.AgenciesResources.Find(FilterDefinition<AgenciesResources>.Empty).ToList();
        }

        public AgenciesResources? Get(string id)
        {
            return _context.AgenciesResources.Find(x => x.Id == id).FirstOrDefault();
        }

        public AgenciesResources Create(AgenciesResources agenciesResources)
        {
            _context.AgenciesResources.InsertOne(agenciesResources);
            return agenciesResources;
        }

        public void Update(string id, AgenciesResources updatedAgenciesResources)
        {
            _context.AgenciesResources.ReplaceOne(x => x.Id == id, updatedAgenciesResources);
        }

        public void Delete(AgenciesResources agenciesResourcesForDeletion)
        {
            if (agenciesResourcesForDeletion.Id != null)
            {
                Delete(agenciesResourcesForDeletion.Id);
            }
        }

        public void Delete(string id)
        {
            _context.AgenciesResources.DeleteOne(x => x.Id == id);
        }
    }
}