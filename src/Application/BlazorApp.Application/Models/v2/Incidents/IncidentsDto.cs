namespace BlazorApp.Application.Models.v2
{
    public class IncidentsDto
    {
        public string? Id { get; set; }
        public string? Status { get; set; }
        public string? StatusFlag { get; set; }
        public DateTime? DetectedAt { get; set; }
        public DateTime? ResolvedAt { get; set; }
        public string? ReportedBy { get; set; }
    }
}