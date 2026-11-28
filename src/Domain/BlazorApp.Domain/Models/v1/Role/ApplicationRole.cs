#nullable enable
namespace BlazorApp.Domain.Models.v1
{
    public class ApplicationRole
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string? Name { get; set; }
        public string? NormalizedName { get; set; }
        public string? ConcurrencyStamp { get; set; }
    }
}


