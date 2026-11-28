using BlazorApp.Domain.Models.v2;
using BlazorApp.Domain.Models.v2;
using MongoDB.Driver;

namespace BlazorApp.Application.Common.v2.Interfaces
{
    public interface IApplicationDbContext
    {
        // Identity collections
        IMongoCollection<ApplicationUser> Users { get; }
        IMongoCollection<ApplicationRole> Roles { get; }
        IMongoCollection<ApplicationUserRole> UserRoles { get; }
        IMongoCollection<ApplicationUserLogin> UserLogins { get; }
        IMongoCollection<ApplicationUserPasskey> UserPasskeys { get; }
        IMongoCollection<ApplicationUserClaim> UserClaims { get; }
        IMongoCollection<ApplicationRoleClaim> RoleClaims { get; }
        IMongoCollection<ApplicationUserToken> UserTokens { get; }

        // Mongo Direct collection
        IMongoCollection<CallerDetails> CallerDetails { get; }
        IMongoCollection<CallerDetails> CallerDetailsJson { get; }

        Task<List<CallerDetails>> GetCallerDetailsRecordsAsync(CancellationToken cancellationToken = default);

    }
}

