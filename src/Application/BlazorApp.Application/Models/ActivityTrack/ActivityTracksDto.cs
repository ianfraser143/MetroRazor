namespace BlazorApp.Application.Models
{
    public class ActivityTracksDto
    {
        public string? Id { get; set; }
        public bool IsActive { get; set; }
        public DateTime? CreateDate { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public string? ParentID { get; set; }
        public string? RefID { get; set; }
        public string? RefType { get; set; }
    }
}

