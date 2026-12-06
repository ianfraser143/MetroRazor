#nullable enable
using BlazorApp.Application.Common.v2.Interfaces;
using BlazorApp.Application.Common.v2.Interfaces.Services;
using BlazorApp.Domain.Models.v2;
using MongoDB.Driver;

namespace BlazorApp.Application.Services.v2
{
    public class DispatchService : IDispatchService
    {
        private readonly IApplicationDbContext _context;

        public DispatchService(IApplicationDbContext context)
        {
            _context = context;
        }

        public List<Dispatch> Get()
        {
            return _context.Dispatch.Find(FilterDefinition<Dispatch>.Empty).ToList();
        }

        public Dispatch? Get(string id)
        {
            return _context.Dispatch.Find(x => x.Id == id).FirstOrDefault();
        }

        public Dispatch Create(Dispatch dispatch)
        {
            _context.Dispatch.InsertOne(dispatch);
            return dispatch;
        }

        public void Update(string id, Dispatch updatedDispatch)
        {
            _context.Dispatch.ReplaceOne(x => x.Id == id, updatedDispatch);
        }

        public void Delete(Dispatch dispatchForDeletion)
        {
            if (dispatchForDeletion.Id != null)
            {
                Delete(dispatchForDeletion.Id);
            }
        }

        public void Delete(string id)
        {
            _context.Dispatch.DeleteOne(x => x.Id == id);
        }
    }
}