using BlazorApp.Domain.Models.v1;
using LiteBus;

namespace BlazorApp.Application.Queries.v1
{
    public class GetNoteByIdQuery : IQuery<Notes?>
    {
        public string Id { get; }
        public GetNoteByIdQuery(string id) => Id = id;
    }
}


