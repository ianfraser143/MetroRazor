#nullable enable
namespace BlazorApp.Domain.Models.v1
{
    public class ApplicationRoleClaim
    {
        public int Id { get; set; }
        public string RoleId { get; set; } = string.Empty;
        public string? ClaimType { get; set; }
        public string? ClaimValue { get; set; }
    }
}


