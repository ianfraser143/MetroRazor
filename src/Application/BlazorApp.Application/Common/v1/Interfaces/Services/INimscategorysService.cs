#nullable enable
using BlazorApp.Domain.Models.v1;

namespace BlazorApp.Application.Common.v1.Interfaces.Services
{
    public interface INimscategorysService
    {
        List<Nimscategorys> Get();
        Nimscategorys? Get(string id);
        Nimscategorys Create(Nimscategorys nimscategories);
        void Update(string id, Nimscategorys updatedNimscategories);
        void Delete(Nimscategorys nimscategoriesForDeletion);
        void Delete(string id);
    }
}
