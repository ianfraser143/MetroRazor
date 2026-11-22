using BlazorApp.Web.Data.Models;
using LiteBus;

namespace BlazorApp.Application.Queries
{
    public class GetAllFloorsQuery : IQuery<List<Floors>>
    {
        // No parameters needed for retrieving all records
    }
}

