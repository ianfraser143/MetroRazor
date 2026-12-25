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

        //Activites
        IMongoCollection<Activites> Activites { get; }
        Task<List<Activites>> GetActivitesRecordsAsync(CancellationToken cancellationToken = default);

        //Agencies
        IMongoCollection<Agencies> Agencies { get; }
        Task<List<Agencies>> GetAgenciesRecordsAsync(CancellationToken cancellationToken = default);

        //AgenciesResources
        IMongoCollection<AgenciesResources> AgenciesResources { get; }
        Task<List<AgenciesResources>> GetAgenciesResourcesRecordsAsync(CancellationToken cancellationToken = default);

        //AppAccounts
        IMongoCollection<AppAccounts> AppAccounts { get; }
        Task<List<AppAccounts>> GetAppAccountsRecordsAsync(CancellationToken cancellationToken = default);

        //AreaStatus
        IMongoCollection<AreaStatus> AreaStatus { get; }
        Task<List<AreaStatus>> GetAreaStatusRecordsAsync(CancellationToken cancellationToken = default);

        //Buildings
        IMongoCollection<Buildings> Buildings { get; }
        Task<List<Buildings>> GetBuildingsRecordsAsync(CancellationToken cancellationToken = default);
        Task<Buildings?> GetBuildingRecordAsync(string id, CancellationToken cancellationToken = default);

        //BuildingTypes
        IMongoCollection<BuildingTypes> BuildingTypes { get; }
        Task<List<BuildingTypes>> GetBuildingTypesRecordsAsync(CancellationToken cancellationToken = default);

        //CallerDetails
        IMongoCollection<CallerDetails> CallerDetails { get; }
        Task<List<CallerDetails>> GetCallerDetailsRecordsAsync(CancellationToken cancellationToken = default);

        //Comments
        IMongoCollection<Comments> Comments { get; }
        Task<List<Comments>> GetCommentsRecordsAsync(CancellationToken cancellationToken = default);

        //Dispatch
        IMongoCollection<Dispatch> Dispatch { get; }
        Task<List<Dispatch>> GetDispatchRecordsAsync(CancellationToken cancellationToken = default);

        //Floors
        IMongoCollection<Floors> Floors { get; }
        Task<List<Floors>> GetFloorsRecordsAsync(CancellationToken cancellationToken = default);

        //Incidents
        IMongoCollection<Incidents> Incidents { get; }
        Task<List<Incidents>> GetIncidentsRecordsAsync(CancellationToken cancellationToken = default);

        //NFIRS
        IMongoCollection<NFIRS> NFIRS { get; }
        Task<List<NFIRS>> GetNFIRSRecordsAsync(CancellationToken cancellationToken = default);

        //Tenants
        IMongoCollection<Tenants> Tenants { get; }
        Task<List<Tenants>> GetTenantsRecordsAsync(CancellationToken cancellationToken = default);

        //RecordStatus
        IMongoCollection<RecordStatus> RecordStatus { get; }
        Task<List<RecordStatus>> GetRecordStatusRecordsAsync(CancellationToken cancellationToken = default);

        //ResourceTracker
        IMongoCollection<ResourceTracker> ResourceTracker { get; }
        Task<List<ResourceTracker>> GetResourceTrackerRecordsAsync(CancellationToken cancellationToken = default);

        //Rooms
        IMongoCollection<Rooms> Rooms { get; }
        Task<List<Rooms>> GetRoomsRecordsAsync(CancellationToken cancellationToken = default);

        //StatusTracker
        IMongoCollection<StatusTracker> StatusTracker { get; }
        Task<List<StatusTracker>> GetStatusTrackerRecordsAsync(CancellationToken cancellationToken = default);






    }
}

/*

Activites
Agencies
AgenciesResources
AppAccounts
AreaStatus
Buildings
BuildingTypes
CallerDetails
Comments
Dispatch
Floors
Incidents
Nfirs
RecordStatus
ResourceTracker
Rooms
StatusTracker


ActivitesService.cs
AgenciesService.cs
AgenciesResourcesService.cs
AppAccountsService.cs
AreaStatusService.cs
BuildingsService.cs
BuildingTypesService.cs
CallerDetailsService.cs
CommentsService.cs
DispatchService.cs
FloorsService.cs
IncidentsService.cs
NfirsService.cs
RecordStatusService.cs
ResourceTrackerService.cs
RoomsService.cs
StatusTrackerService.cs


 */