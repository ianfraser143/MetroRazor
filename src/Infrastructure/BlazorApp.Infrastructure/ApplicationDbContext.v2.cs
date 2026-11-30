#nullable enable
using MongoDB.Driver;
using V2Models = BlazorApp.Domain.Models.v2;
using IV2Context = BlazorApp.Application.Common.v2.Interfaces.IApplicationDbContext;

namespace BlazorApp.Web.Data
{
    public partial class ApplicationDbContext : IV2Context
    {
        IMongoCollection<V2Models.ApplicationUser> IV2Context.Users =>
            _database.GetCollection<V2Models.ApplicationUser>("Users");

        IMongoCollection<V2Models.ApplicationRole> IV2Context.Roles =>
            _database.GetCollection<V2Models.ApplicationRole>("Roles");

        IMongoCollection<V2Models.ApplicationUserRole> IV2Context.UserRoles =>
            _database.GetCollection<V2Models.ApplicationUserRole>("UserRoles");

        IMongoCollection<V2Models.ApplicationUserLogin> IV2Context.UserLogins =>
            _database.GetCollection<V2Models.ApplicationUserLogin>("UserLogins");

        IMongoCollection<V2Models.ApplicationUserPasskey> IV2Context.UserPasskeys =>
            _database.GetCollection<V2Models.ApplicationUserPasskey>("UserPasskeys");

        IMongoCollection<V2Models.ApplicationUserClaim> IV2Context.UserClaims =>
            _database.GetCollection<V2Models.ApplicationUserClaim>("UserClaims");

        IMongoCollection<V2Models.ApplicationRoleClaim> IV2Context.RoleClaims =>
            _database.GetCollection<V2Models.ApplicationRoleClaim>("RoleClaims");

        IMongoCollection<V2Models.ApplicationUserToken> IV2Context.UserTokens =>
            _database.GetCollection<V2Models.ApplicationUserToken>("UserTokens");

        IMongoCollection<V2Models.CallerDetails> IV2Context.CallerDetails =>
            _dmsDatabase.GetCollection<V2Models.CallerDetails>("callerdetails");



        Task<List<V2Models.CallerDetails>> IV2Context.GetCallerDetailsRecordsAsync(CancellationToken cancellationToken) =>
            _dmsDatabase.GetCollection<V2Models.CallerDetails>("callerdetails")
                .Find(Builders<V2Models.CallerDetails>.Filter.Empty)
                .ToListAsync(cancellationToken);



    }
}

