#nullable enable
using BlazorApp.Application.Common.v2.Interfaces;
using BlazorApp.Application.Common.v2.Interfaces.Services;
using BlazorApp.Domain.Models.v2;
using MongoDB.Driver;

namespace BlazorApp.Application.Services.v2
{
    public class CallerDetailsService : ICallerDetailsService
    {
        private readonly IApplicationDbContext _context;

        public CallerDetailsService(IApplicationDbContext context)
        {
            _context = context;
        }

        public List<CallerDetails> Get()
        {
            return _context.CallerDetails.Find(FilterDefinition<CallerDetails>.Empty).ToList();
        }

        public CallerDetails? Get(string id)
        {
            return _context.CallerDetails.Find(x => x.Id == id).FirstOrDefault();
        }

        public CallerDetails Create(CallerDetails callerDetails)
        {
            _context.CallerDetails.InsertOne(callerDetails);
            return callerDetails;
        }

        public void Update(string id, CallerDetails updatedCallerDetails)
        {
            _context.CallerDetails.ReplaceOne(x => x.Id == id, updatedCallerDetails);
        }

        public void Delete(CallerDetails callerDetailsForDeletion)
        {
            if (callerDetailsForDeletion.Id != null)
            {
                Delete(callerDetailsForDeletion.Id);
            }
        }

        public void Delete(string id)
        {
            _context.CallerDetails.DeleteOne(x => x.Id == id);
        }
    }
}
