namespace BlazorApp.Application.Models.v2
{
    public class RoomsDto
    {
        public string? Id { get; set; }
        public bool? IsActive { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public string? BuildingId { get; set; }
        public string? FloorId { get; set; }
    }
}