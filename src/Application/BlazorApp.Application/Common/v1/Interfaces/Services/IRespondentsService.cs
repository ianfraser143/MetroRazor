#nullable enable
using BlazorApp.Domain.Models.v1;

namespace BlazorApp.Application.Common.v1.Interfaces.Services
{
    public interface IRespondentsService
    {
        List<Respondents> Get();
        Respondents? Get(string id);
        Respondents Create(Respondents respondents);
        void Update(string id, Respondents updatedRespondents);
        void Delete(Respondents respondentsForDeletion);
        void Delete(string id);
    }
}

