namespace BlazorApp.Application.Models.v2
{
    public class CallerDetailsDto
    {
        public string? Id { get; set; }
        public string? source { get; set; }
        public string? report { get; set; }
        public bool? isActive { get; set; }
        public DateTime? createdAt { get; set; }
        public DateTime? updatedAt { get; set; }
    }
}