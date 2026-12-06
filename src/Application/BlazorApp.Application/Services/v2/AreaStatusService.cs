#nullable enable
using BlazorApp.Application.Common.v2.Interfaces;
using BlazorApp.Application.Common.v2.Interfaces.Services;
using BlazorApp.Domain.Models.v2;
using MongoDB.Driver;

namespace BlazorApp.Application.Services.v2
{
    public class AreaStatusService : IAreaStatusService
    {
        private readonly IApplicationDbContext _context;

        public AreaStatusService(IApplicationDbContext context)
        {
            _context = context;
        }

        public List<AreaStatus> Get()
        {
            return _context.AreaStatus.Find(FilterDefinition<AreaStatus>.Empty).ToList();
        }

        public AreaStatus? Get(string id)
        {
            return _context.AreaStatus.Find(x => x.Id == id).FirstOrDefault();
        }

        public AreaStatus Create(AreaStatus areaStatus)
        {
            _context.AreaStatus.InsertOne(areaStatus);
            return areaStatus;
        }

        public void Update(string id, AreaStatus updatedAreaStatus)
        {
            _context.AreaStatus.ReplaceOne(x => x.Id == id, updatedAreaStatus);
        }

        public void Delete(AreaStatus areaStatusForDeletion)
        {
            if (areaStatusForDeletion.Id != null)
            {
                Delete(areaStatusForDeletion.Id);
            }
        }

        public void Delete(string id)
        {
            _context.AreaStatus.DeleteOne(x => x.Id == id);
        }
    }
}