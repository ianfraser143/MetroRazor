namespace BlazorApp.Application.Models.v1
{
    public class FloorsDto
    {
        public string? Id { get; set; }
        public bool IsActive { get; set; }
        public DateTime? CreateDate { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public string? BuildingID { get; set; }
        public string? FloorNumber { get; set; }
        public string? Name { get; set; }
    }
}

