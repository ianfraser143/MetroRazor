using BlazorApp.Web.Data.Models;
using LiteBus;

namespace BlazorApp.Application.Queries
{
    public class GetAllRoomsQuery : IQuery<List<Rooms>>
    {
        // No parameters needed for retrieving all records
    }
}

