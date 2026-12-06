namespace BlazorApp.Application.Models.v2
{
    public class CommentsDto
    {
        public string? Id { get; set; }
        public string? ResourceId { get; set; }
        public string? UserId { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}