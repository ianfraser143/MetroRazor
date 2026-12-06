#nullable enable
using BlazorApp.Application.Common.v2.Interfaces;
using BlazorApp.Application.Common.v2.Interfaces.Services;
using BlazorApp.Domain.Models.v2;
using MongoDB.Driver;

namespace BlazorApp.Application.Services.v2
{
    public class ActivitesService : IActivitesService
    {
        private readonly IApplicationDbContext _context;

        public ActivitesService(IApplicationDbContext context)
        {
            _context = context;
        }

        public List<Activites> Get()
        {
            return _context.Activites.Find(FilterDefinition<Activites>.Empty).ToList();
        }

        public Activites? Get(string id)
        {
            return _context.Activites.Find(x => x.Id == id).FirstOrDefault();
        }

        public Activites Create(Activites activites)
        {
            _context.Activites.InsertOne(activites);
            return activites;
        }

        public void Update(string id, Activites updatedActivites)
        {
            _context.Activites.ReplaceOne(x => x.Id == id, updatedActivites);
        }

        public void Delete(Activites activitesForDeletion)
        {
            if (activitesForDeletion.Id != null)
            {
                Delete(activitesForDeletion.Id);
            }
        }

        public void Delete(string id)
        {
            _context.Activites.DeleteOne(x => x.Id == id);
        }
    }
}