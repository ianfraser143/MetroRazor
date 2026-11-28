using BlazorApp.Domain.Models.v1;
using LiteBus;

namespace BlazorApp.Application.Queries.v1
{
    public class GetAllNoteQuery : IQuery<List<Notes>>
    {
        // No parameters needed for retrieving all records
    }
}

