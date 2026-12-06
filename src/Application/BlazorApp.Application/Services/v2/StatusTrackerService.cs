#nullable enable
using BlazorApp.Application.Common.v2.Interfaces;
using BlazorApp.Application.Common.v2.Interfaces.Services;
using BlazorApp.Domain.Models.v2;
using MongoDB.Driver;

namespace BlazorApp.Application.Services.v2
{
    public class StatusTrackerService : IStatusTrackerService
    {
        private readonly IApplicationDbContext _context;

        public StatusTrackerService(IApplicationDbContext context)
        {
            _context = context;
        }

        public List<StatusTracker> Get()
        {
            return _context.StatusTracker.Find(FilterDefinition<StatusTracker>.Empty).ToList();
        }

        public StatusTracker? Get(string id)
        {
            return _context.StatusTracker.Find(x => x.Id == id).FirstOrDefault();
        }

        public StatusTracker Create(StatusTracker statusTracker)
        {
            _context.StatusTracker.InsertOne(statusTracker);
            return statusTracker;
        }

        public void Update(string id, StatusTracker updatedStatusTracker)
        {
            _context.StatusTracker.ReplaceOne(x => x.Id == id, updatedStatusTracker);
        }

        public void Delete(StatusTracker statusTrackerForDeletion)
        {
            if (statusTrackerForDeletion.Id != null)
            {
                Delete(statusTrackerForDeletion.Id);
            }
        }

        public void Delete(string id)
        {
            _context.StatusTracker.DeleteOne(x => x.Id == id);
        }
    }
}