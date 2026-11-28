#nullable enable
using BlazorApp.Domain.Models.v1;

namespace BlazorApp.Application.Common.v1.Interfaces.Services
{
    public interface ISuitesService
    {
        List<Suites> Get();
        Suites? Get(string id);
        Suites Create(Suites suites);
        void Update(string id, Suites updatedSuites);
        void Delete(Suites suitesForDeletion);
        void Delete(string id);
    }
}

