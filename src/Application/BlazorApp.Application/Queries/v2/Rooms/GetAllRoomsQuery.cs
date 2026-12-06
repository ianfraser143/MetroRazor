// GetAllRoomsQuery.cs
using BlazorApp.Domain.Models.v2;
using LiteBus;

namespace BlazorApp.Application.Queries.v2
{
    public class GetAllRoomsQuery : IQuery<List<Rooms>>
    {
        // No parameters needed for retrieving all records
    }
}