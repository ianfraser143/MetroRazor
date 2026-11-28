#nullable enable
using BlazorApp.Domain.Models.v2;

namespace BlazorApp.Application.Common.v2.Interfaces.Services
{
    public interface ICallerDetailsService
    {
        List<CallerDetails> Get();
        CallerDetails? Get(string id);
        CallerDetails Create(CallerDetails callerDetails);
        void Update(string id, CallerDetails updatedCallerDetails);
        void Delete(CallerDetails callerDetailsForDeletion);
        void Delete(string id);
    }
}

