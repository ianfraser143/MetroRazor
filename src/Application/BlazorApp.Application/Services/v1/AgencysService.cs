#nullable enable
using BlazorApp.Application.Common.v1.Interfaces;
using BlazorApp.Application.Common.v1.Interfaces.Services;
using BlazorApp.Domain.Models.v1;
using MongoDB.Driver;

namespace BlazorApp.Application.Services.v1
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
            return _context.Agencys.Find(FilterDefinition<Agencys>.Empty).ToList();
        }

        public Agencys? Get(string id)
        {
            return _context.Agencys.Find(x => x._id == id).FirstOrDefault();
        }

        public Agencys Create(Agencys agencys)
        {
            _context.Agencys.InsertOne(agencys);
            return agencys;
        }

        public void Update(string id, Agencys updatedAgencys)
        {
            _context.Agencys.ReplaceOne(x => x._id == id, updatedAgencys);
        }

        public void Delete(Agencys agencysForDeletion)
        {
            if (agencysForDeletion._id != null)
            {
                Delete(agencysForDeletion._id);
            }
        }

        public void Delete(string id)
        {
            _context.Agencys.DeleteOne(x => x._id == id);
        }
    }
}
