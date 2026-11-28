namespace BlazorApp.Application.Models.v1
{
    public class EventsDto
    {
        public string? Id { get; set; }
        public bool IsActive { get; set; }
        public DateTime? CreateDate { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public string? IncidentID { get; set; }
        public string? Description { get; set; }
        public string? Priority { get; set; }
    }
}

