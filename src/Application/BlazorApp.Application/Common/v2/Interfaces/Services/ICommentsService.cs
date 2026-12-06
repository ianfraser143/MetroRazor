#nullable enable
using BlazorApp.Domain.Models.v2;

namespace BlazorApp.Application.Common.v2.Interfaces.Services
{
    public interface ICommentsService
    {
        List<Comments> Get();
        Comments? Get(string id);
        Comments Create(Comments comments);
        void Update(string id, Comments updatedComments);
        void Delete(Comments commentsForDeletion);
        void Delete(string id);
    }
}