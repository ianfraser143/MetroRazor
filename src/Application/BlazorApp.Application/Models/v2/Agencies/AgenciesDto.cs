using BlazorApp.Domain.Models.v2;

namespace BlazorApp.Application.Models.v2
{
    public class AgenciesDto
    {
        public string? Id { get; set; }
        public string? name { get; set; }
        public string? city { get; set; }
        public string? state { get; set; }
        public DateTime? createdAt { get; set; }
        public DateTime? updatedAt { get; set; }
        public Agency[]? agencies { get; set; }
    }
}