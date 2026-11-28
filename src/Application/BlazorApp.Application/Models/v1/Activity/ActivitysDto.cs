using BlazorApp.Domain.Models.v1;

namespace BlazorApp.Application.Models.v1
{
    public class ActivitysDto
    {
        public string? Id { get; set; }
        public bool IsActive { get; set; }
        public DateTime? CreateDate { get; set; }
        public DateTime? ModifiedDate { get; set; }

        public string? Description { get; set; }
        public Agencys? Agencys { get; set; }
        public StatusOptions? StatusOptions { get; set; }
    }
}


