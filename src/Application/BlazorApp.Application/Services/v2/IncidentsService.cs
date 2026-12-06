#nullable enable
using BlazorApp.Application.Common.v2.Interfaces;
using BlazorApp.Application.Common.v2.Interfaces.Services;
using BlazorApp.Domain.Models.v2;
using MongoDB.Driver;

namespace BlazorApp.Application.Services.v2
{
    public class IncidentsService : IIncidentsService
    {
        private readonly IApplicationDbContext _context;

        public IncidentsService(IApplicationDbContext context)
        {
            _context = context;
        }

        public List<Incidents> Get()
        {
            return _context.Incidents.Find(FilterDefinition<Incidents>.Empty).ToList();
        }

        public Incidents? Get(string id)
        {
            return _context.Incidents.Find(x => x.Id == id).FirstOrDefault();
        }

        public Incidents Create(Incidents incidents)
        {
            _context.Incidents.InsertOne(incidents);
            return incidents;
        }

        public void Update(string id, Incidents updatedIncidents)
        {
            _context.Incidents.ReplaceOne(x => x.Id == id, updatedIncidents);
        }

        public void Delete(Incidents incidentsForDeletion)
        {
            if (incidentsForDeletion.Id != null)
            {
                Delete(incidentsForDeletion.Id);
            }
        }

        public void Delete(string id)
        {
            _context.Incidents.DeleteOne(x => x.Id == id);
        }
    }
}