#nullable enable
using BlazorApp.Application.Common.v1.Interfaces;
using BlazorApp.Application.Common.v1.Interfaces.Services;
using BlazorApp.Domain.Models.v1;
using MongoDB.Driver;

namespace BlazorApp.Application.Services.v1
{
    public class NimstypesService : INimstypesService
    {
        private readonly IApplicationDbContext _context;

        public NimstypesService(IApplicationDbContext context)
        {
            _context = context;
        }

        public List<Nimstypes> Get()
        {
            return _context.Nimstypes.Find(FilterDefinition<Nimstypes>.Empty).ToList();
        }

        public Nimstypes? Get(string id)
        {
            return _context.Nimstypes.Find(x => x._id == id).FirstOrDefault();
        }

        public Nimstypes Create(Nimstypes nimstypes)
        {
            _context.Nimstypes.InsertOne(nimstypes);
            return nimstypes;
        }

        public void Update(string id, Nimstypes updatedNimstypes)
        {
            _context.Nimstypes.ReplaceOne(x => x._id == id, updatedNimstypes);
        }

        public void Delete(Nimstypes nimstypesForDeletion)
        {
            if (nimstypesForDeletion._id != null)
            {
                Delete(nimstypesForDeletion._id);
            }
        }

        public void Delete(string id)
        {
            _context.Nims.DeleteOne(x => x._id == id);
        }
    }
}

