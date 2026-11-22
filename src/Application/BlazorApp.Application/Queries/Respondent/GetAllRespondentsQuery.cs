using BlazorApp.Web.Data.Models;
using LiteBus;

namespace BlazorApp.Application.Queries
{
    public class GetAllRespondentsQuery : IQuery<List<Respondents>>
    {
        // No parameters needed for retrieving all records
    }
}

