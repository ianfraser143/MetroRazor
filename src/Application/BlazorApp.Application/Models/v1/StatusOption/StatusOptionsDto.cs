namespace BlazorApp.Application.Models.v1
{
    public class StatusOptionsDto
    {
        public string? Id { get; set; }
        public bool IsActive { get; set; }
        public DateTime? CreateDate { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public string? Name { get; set; }
    }
}

