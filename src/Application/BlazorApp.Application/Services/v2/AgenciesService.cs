#nullable enable
using BlazorApp.Application.Common.v2.Interfaces;
using BlazorApp.Application.Common.v2.Interfaces.Services;
using BlazorApp.Domain.Models.v2;
using MongoDB.Driver;

namespace BlazorApp.Application.Services.v2
{
    public class AgenciesService : IAgenciesService
    {
        private readonly IApplicationDbContext _context;

        public AgenciesService(IApplicationDbContext context)
        {
            _context = context;
        }

        public List<Agencies> Get()
        {
            return _context.Agencies.Find(FilterDefinition<Agencies>.Empty).ToList();
        }

        public Agencies? Get(string id)
        {
            return _context.Agencies.Find(x => x.Id == id).FirstOrDefault();
        }

        public Agencies Create(Agencies agencies)
        {
            _context.Agencies.InsertOne(agencies);
            return agencies;
        }

        public void Update(string id, Agencies updatedAgencies)
        {
            _context.Agencies.ReplaceOne(x => x.Id == id, updatedAgencies);
        }

        public void Delete(Agencies agenciesForDeletion)
        {
            if (agenciesForDeletion.Id != null)
            {
                Delete(agenciesForDeletion.Id);
            }
        }

        public void Delete(string id)
        {
            _context.Agencies.DeleteOne(x => x.Id == id);
        }
    }
}