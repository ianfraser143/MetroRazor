using BlazorApp.Domain.Models.v2;

namespace BlazorApp.Application.Models.v2
{
    public class NFIRSDto
    {
        public string? Id { get; set; }
        public string? system { get; set; }
        public string? field { get; set; }
        public DateTime? createdAt { get; set; }
        public DateTime? updatedAt { get; set; }

        public NFIRSSeries[]? series { get; set; }
    }
}