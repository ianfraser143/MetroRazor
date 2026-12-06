// GetAllCommentsQuery.cs
using BlazorApp.Domain.Models.v2;
using LiteBus;

namespace BlazorApp.Application.Queries.v2
{
    public class GetAllCommentsQuery : IQuery<List<Comments>>
    {
        // No parameters needed for retrieving all records
    }

    public class GetCommentsByIdQuery : IQuery<Comments?>
    {
        public string Id { get; }
        public GetCommentsByIdQuery(string id) => Id = id;
    }
}