namespace BlazorApp.Application.Models.v2
{
    public class AppAccountsDto
    {
        public string? Id { get; set; }
        public string? username { get; set; }
        public string? email { get; set; }
        public string? firstName { get; set; }
        public string? lastName { get; set; }
        public string? role { get; set; }
        public bool? isActive { get; set; }
        public string? isEmailVerified { get; set; }
        public bool? mfaEnabled { get; set; }
        public string? agenciesId_Id { get; set; }
        public string? department { get; set; }
        public DateTime? lastLoginAt { get; set; }
        public DateTime? passwordChangedAt { get; set; }
        public DateTime? createdAt { get; set; }
        public DateTime? updatedAt { get; set; }

        public string? agencies_Id { get; set; }
    }
}