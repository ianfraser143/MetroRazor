using BlazorApp.Web.Data.Models;
using LiteBus;

namespace BlazorApp.Application.Queries
{
    public class GetAllActivityTracksQuery : IQuery<List<ActivityTracks>>
    {
        // No parameters needed for retrieving all records
    }
}

