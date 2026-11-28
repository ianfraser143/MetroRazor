#nullable enable
using BlazorApp;
using BlazorApp.Application.Common.v2.Interfaces;
using BlazorApp.Application.Common.v2.Interfaces.Services;
using BlazorApp.Domain.Models.v2;
using MongoDB.Driver;
using System.Text.Json;

namespace BlazorApp.Application.Services.v2
{
    public class CallerDetailsService : ICallerDetailsService
    {
        private readonly IApplicationDbContext _context;
        private readonly string _filePath = @"/src/Domain/BlazorApp.Domain/seedJson/callerdetails.json";

        public CallerDetailsService(IApplicationDbContext context)
        {
            _context = context;
        }

        
        public async Task<List<CallerDetails>> GetAllCallerDetailsAsync()
        {
            if (!File.Exists(_filePath))
            {
                return new List<CallerDetails>();
            }

            var json = await File.ReadAllTextAsync(_filePath);

            return JsonSerializer.Deserialize<List<CallerDetails>>(json)
                   ?? new List<CallerDetails>();

            return _context.CallerDetailsJson.Find(FilterDefinition<CallerDetails>.Empty).ToList();


        }
        public CallerDetails? GetCallerDetailsAsync(string id)
        {
            return _context.CallerDetailsJson.Find(x => x._id == id).FirstOrDefault();
        }
        public List<CallerDetails> Get()
        {
            return _context.CallerDetails.Find(FilterDefinition<CallerDetails>.Empty).ToList();
        }

        public CallerDetails? Get(string id)
        {
            return _context.CallerDetails.Find(x => x._id == id).FirstOrDefault();
        }

        public CallerDetails Create(CallerDetails callerDetails)
        {
            _context.CallerDetails.InsertOne(callerDetails);
            return callerDetails;
        }

        public void Update(string id, CallerDetails updatedCallerDetails)
        {
            _context.CallerDetails.ReplaceOne(x => x._id == id, updatedCallerDetails);
        }

        public void Delete(CallerDetails callerDetailsForDeletion)
        {
            if (callerDetailsForDeletion._id != null)
            {
                Delete(callerDetailsForDeletion._id);
            }
        }

        public void Delete(string id)
        {
            _context.CallerDetails.DeleteOne(x => x._id == id);
        }
    }
}

//var employees = await GetAllEmployeesAsync("employees.json");

//foreach (var employee in employees)
//{
//    Console.WriteLine($"{employee.Id} - {employee.Name}");
//}