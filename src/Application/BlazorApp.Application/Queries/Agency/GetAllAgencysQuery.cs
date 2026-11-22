using BlazorApp.Web.Data.Models;
using LiteBus;

namespace BlazorApp.Application.Queries
{
    public class GetAllAgencysQuery : IQuery<List<Agencys>>
    {
        // No parameters needed for retrieving all records
    }
}

