#nullable enable
namespace BlazorApp.Domain.Models.v2
{
    public class ApplicationUserToken
    {
        public string UserId { get; set; } = string.Empty;
        public string LoginProvider { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string? Value { get; set; }
    }
}


