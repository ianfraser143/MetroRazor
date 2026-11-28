#nullable enable
using BlazorApp.Application.Common.v1.Interfaces;
using BlazorApp.Application.Common.v1.Interfaces.Services;
using BlazorApp.Domain.Models.v1;
using MongoDB.Driver;

namespace BlazorApp.Application.Services.v1
{
    public class ActivitysService : IActivitysService
    {
        private readonly IApplicationDbContext _context;

        public ActivitysService(IApplicationDbContext context)
        {
            _context = context;
        }

        public List<Activitys> Get()
        {
            return _context.Activities.Find(FilterDefinition<Activitys>.Empty).ToList();
        }

        public Activitys? Get(string id)
        {
            return _context.Activities.Find(x => x._id == id).FirstOrDefault();
        }

        public Activitys Create(Activitys activities)
        {
            _context.Activities.InsertOne(activities);
            return activities;
        }

        public void Update(string id, Activitys updatedActivities)
        {
            _context.Activities.ReplaceOne(x => x._id == id, updatedActivities);
        }

        public void Delete(Activitys activitiesForDeletion)
        {
            if (activitiesForDeletion._id != null)
            {
                Delete(activitiesForDeletion._id);
            }
        }

        public void Delete(string id)
        {
            _context.Activities.DeleteOne(x => x._id == id);
        }
    }
}
