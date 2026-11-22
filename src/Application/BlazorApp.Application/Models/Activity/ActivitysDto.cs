using BlazorApp.Web.Data.Models;

namespace BlazorApp.Application.Models
{
    public class ActivitysDto
    {
        public string? Id { get; set; }
        public bool IsActive { get; set; }
        public DateTime? CreateDate { get; set; }
        public DateTime? ModifiedDate { get; set; }

        public string? Description { get; set; }
        public Agencys? Agencies { get; set; }
        public StatusOptions? StatusOptions { get; set; }
    }
}


