#nullable enable
using BlazorApp.Application.Common.v2.Interfaces;
using BlazorApp.Application.Common.v2.Interfaces.Services;
using BlazorApp.Domain.Models.v2;
using MongoDB.Driver;

namespace BlazorApp.Application.Services.v2
{
    public class NFIRSService : INFIRSService
    {
        private readonly IApplicationDbContext _context;

        public NFIRSService(IApplicationDbContext context)
        {
            _context = context;
        }

        public List<NFIRS> Get()
        {
            return _context.NFIRS.Find(FilterDefinition<NFIRS>.Empty).ToList();
        }

        public NFIRS? Get(string id)
        {
            return _context.NFIRS.Find(x => x.Id == id).FirstOrDefault();
        }

        public NFIRS Create(NFIRS nfirs)
        {
            _context.NFIRS.InsertOne(nfirs);
            return nfirs;
        }

        public void Update(string id, NFIRS updatedNfirs)
        {
            _context.NFIRS.ReplaceOne(x => x.Id == id, updatedNfirs);
        }

        public void Delete(NFIRS nfirsForDeletion)
        {
            if (nfirsForDeletion.Id != null)
            {
                Delete(nfirsForDeletion.Id);
            }
        }

        public void Delete(string id)
        {
            _context.NFIRS.DeleteOne(x => x.Id == id);
        }
    }
}