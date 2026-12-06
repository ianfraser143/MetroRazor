namespace BlazorApp.Application.Models.v2
{
    public class FloorsDto
    {
        public string? Id { get; set; }
        public string? FloorId { get; set; }
        public string? Name { get; set; }
        public bool? IsActive { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string? BuildingId { get; set; }
        public int? FloorNumber { get; set; }
    }
}