namespace BlazorApp.Application.Models.v1
{
    public class RoomsDto
    {
        public string? Id { get; set; }
        public bool IsActive { get; set; }
        public DateTime? CreateDate { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public string? DisplayName { get; set; }
        public string? SquareFeet { get; set; }
        public string? Description { get; set; }
        public string? BuildingID { get; set; }
        public string? FloorID { get; set; }
    }
}

