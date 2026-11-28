using BlazorApp.Domain.Models.v1;

namespace BlazorApp.Application.Models.v1
{
    public class BuildingsDto
    {
        public string? Id { get; set; }
        public bool IsActive { get; set; }
        public DateTime? CreateDate { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? Street { get; set; }
        public string? Zip { get; set; }
        public string? Height { get; set; }
        public string? Owner { get; set; }
        public string? Phone { get; set; }
        public string? Description { get; set; }
        public string? SquareFeet { get; set; }
        public BuildingTypes? BuildingTypes { get; set; }
    }
}

