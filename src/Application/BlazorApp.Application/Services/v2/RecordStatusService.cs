#nullable enable
using BlazorApp.Application.Common.v2.Interfaces;
using BlazorApp.Application.Common.v2.Interfaces.Services;
using BlazorApp.Domain.Models.v2;
using MongoDB.Driver;

namespace BlazorApp.Application.Services.v2
{
    public class RecordStatusService : IRecordStatusService
    {
        private readonly IApplicationDbContext _context;

        public RecordStatusService(IApplicationDbContext context)
        {
            _context = context;
        }

        public List<RecordStatus> Get()
        {
            return _context.RecordStatus.Find(FilterDefinition<RecordStatus>.Empty).ToList();
        }

        public RecordStatus? Get(string id)
        {
            return _context.RecordStatus.Find(x => x.Id == id).FirstOrDefault();
        }

        public RecordStatus Create(RecordStatus recordStatus)
        {
            _context.RecordStatus.InsertOne(recordStatus);
            return recordStatus;
        }

        public void Update(string id, RecordStatus updatedRecordStatus)
        {
            _context.RecordStatus.ReplaceOne(x => x.Id == id, updatedRecordStatus);
        }

        public void Delete(RecordStatus recordStatusForDeletion)
        {
            if (recordStatusForDeletion.Id != null)
            {
                Delete(recordStatusForDeletion.Id);
            }
        }

        public void Delete(string id)
        {
            _context.RecordStatus.DeleteOne(x => x.Id == id);
        }
    }
}