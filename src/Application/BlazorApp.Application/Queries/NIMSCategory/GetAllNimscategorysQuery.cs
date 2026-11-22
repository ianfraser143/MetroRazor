using BlazorApp.Web.Data.Models;
using LiteBus;

namespace BlazorApp.Application.Queries
{
    public class GetAllNimscategorysQuery : IQuery<List<Nimscategorys>>
    {
        // No parameters needed for retrieving all records
    }
}

