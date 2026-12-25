#nullable enable
using BlazorApp.Domain.Models.v2;
using MongoDB.Driver;
using IV2Context = BlazorApp.Application.Common.v2.Interfaces.IApplicationDbContext;
using V2Models = BlazorApp.Domain.Models.v2;

namespace BlazorApp.Web.Data
{

    //    activites
    //agencies
    //    agenciesResources
    //    appAccounts
    //    areaStatus
    //    buildings
    //    buildingTypes
    //    callerdetails
    //    comments
    //    dispatch
    //    floors
    //    Incidents
    //    nfirs
    //    recordStatus
    //    resourceTracker
    //    rooms
    //    statusTracker



    public partial class ApplicationDbContext : IV2Context
    {
        public IMongoCollection<Activites> Activites =>
            _dmsDatabase.GetCollection<Activites>("activites");

        public IMongoCollection<Agencies> Agencies =>
            _dmsDatabase.GetCollection<Agencies>("agencies");

        public IMongoCollection<AgenciesResources> AgenciesResources =>
            _dmsDatabase.GetCollection<AgenciesResources>("agenciesResources");

        public IMongoCollection<AppAccounts> AppAccounts =>
            _dmsDatabase.GetCollection<AppAccounts>("appAccounts");

        public IMongoCollection<AreaStatus> AreaStatus =>
            _dmsDatabase.GetCollection<AreaStatus>("areaStatus");

        public IMongoCollection<Comments> Comments =>
            _dmsDatabase.GetCollection<Comments>("comments");

        public IMongoCollection<Dispatch> Dispatch =>
            _dmsDatabase.GetCollection<Dispatch>("dispatch");

        public IMongoCollection<Incidents> Incidents =>
            _dmsDatabase.GetCollection<Incidents>("Incidents");

        public IMongoCollection<NFIRS> NFIRS =>
            _dmsDatabase.GetCollection<NFIRS>("nfirs");

        public IMongoCollection<Tenants> Tenants =>
            _dmsDatabase.GetCollection<Tenants>("tenants");

        public IMongoCollection<RecordStatus> RecordStatus =>
            _dmsDatabase.GetCollection<RecordStatus>("recordStatus");

        public IMongoCollection<ResourceTracker> ResourceTracker =>
            _dmsDatabase.GetCollection<ResourceTracker>("resourceTracker");

        public IMongoCollection<StatusTracker> StatusTracker =>
            _dmsDatabase.GetCollection<StatusTracker>("statusTracker");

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

        IMongoCollection<CallerDetails> IV2Context.CallerDetails =>
            _dmsDatabase.GetCollection<CallerDetails>("callerdetails");

        IMongoCollection<V2Models.Buildings> IV2Context.Buildings =>
            _dmsDatabase.GetCollection<V2Models.Buildings>("buildings");

        IMongoCollection<V2Models.BuildingTypes> IV2Context.BuildingTypes =>
            _dmsDatabase.GetCollection<V2Models.BuildingTypes>("buildingTypes");

        IMongoCollection<V2Models.Floors> IV2Context.Floors =>
            _dmsDatabase.GetCollection<V2Models.Floors>("floors");

        IMongoCollection<V2Models.Rooms> IV2Context.Rooms =>
            _dmsDatabase.GetCollection<V2Models.Rooms>("rooms");

        public Task<List<Activites>> GetActivitesRecordsAsync(CancellationToken cancellationToken = default) =>
            _dmsDatabase.GetCollection<V2Models.Activites>("activites")
                .Find(Builders<V2Models.Activites>.Filter.Empty)
                .ToListAsync(cancellationToken);

        public Task<List<Agencies>> GetAgenciesRecordsAsync(CancellationToken cancellationToken = default) =>
            _dmsDatabase.GetCollection<V2Models.Agencies>("agencies")
                .Find(Builders<V2Models.Agencies>.Filter.Empty)
                .ToListAsync(cancellationToken);

        public Task<List<AgenciesResources>> GetAgenciesResourcesRecordsAsync(CancellationToken cancellationToken = default) =>
            _dmsDatabase.GetCollection<V2Models.AgenciesResources>("agenciesResources")
                .Find(Builders<V2Models.AgenciesResources>.Filter.Empty)
                .ToListAsync(cancellationToken);

        public Task<List<AppAccounts>> GetAppAccountsRecordsAsync(CancellationToken cancellationToken = default) =>
            _dmsDatabase.GetCollection<V2Models.AppAccounts>("appAccounts")
                .Find(Builders<V2Models.AppAccounts>.Filter.Empty)
                .ToListAsync(cancellationToken);

        public Task<List<AreaStatus>> GetAreaStatusRecordsAsync(CancellationToken cancellationToken = default) =>
            _dmsDatabase.GetCollection<V2Models.AreaStatus>("areaStatus")
                .Find(Builders<V2Models.AreaStatus>.Filter.Empty)
                .ToListAsync(cancellationToken);

        public Task<List<Comments>> GetCommentsRecordsAsync(CancellationToken cancellationToken = default) =>
            _dmsDatabase.GetCollection<V2Models.Comments>("comments")
                .Find(Builders<V2Models.Comments>.Filter.Empty)
                .ToListAsync(cancellationToken);

        public Task<List<Dispatch>> GetDispatchRecordsAsync(CancellationToken cancellationToken = default) =>
            _dmsDatabase.GetCollection<V2Models.Dispatch>("dispatch")
                .Find(Builders<V2Models.Dispatch>.Filter.Empty)
                .ToListAsync(cancellationToken);

        public Task<List<Incidents>> GetIncidentsRecordsAsync(CancellationToken cancellationToken = default) =>
            _dmsDatabase.GetCollection<V2Models.Incidents>("Incidents")
                .Find(Builders<V2Models.Incidents>.Filter.Empty)
                .ToListAsync(cancellationToken);

        public Task<List<NFIRS>> GetNFIRSRecordsAsync(CancellationToken cancellationToken = default) =>
            _dmsDatabase.GetCollection<V2Models.NFIRS>("nfirs")
                .Find(Builders<V2Models.NFIRS>.Filter.Empty)
                .ToListAsync(cancellationToken);

        public Task<List<Tenants>> GetTenantsRecordsAsync(CancellationToken cancellationToken = default) =>
            _dmsDatabase.GetCollection<V2Models.Tenants>("tenants")
                .Find(Builders<V2Models.Tenants>.Filter.Empty)
                .ToListAsync(cancellationToken);

        public Task<List<RecordStatus>> GetRecordStatusRecordsAsync(CancellationToken cancellationToken = default) =>
            _dmsDatabase.GetCollection<V2Models.RecordStatus>("recordStatus")
                .Find(Builders<V2Models.RecordStatus>.Filter.Empty)
                .ToListAsync(cancellationToken);

        public Task<List<ResourceTracker>> GetResourceTrackerRecordsAsync(CancellationToken cancellationToken = default) =>
            _dmsDatabase.GetCollection<V2Models.ResourceTracker>("resourceTracker")
                .Find(Builders<V2Models.ResourceTracker>.Filter.Empty)
                .ToListAsync(cancellationToken);

        public Task<List<StatusTracker>> GetStatusTrackerRecordsAsync(CancellationToken cancellationToken = default) =>
            _dmsDatabase.GetCollection<V2Models.StatusTracker>("statusTracker")
                .Find(Builders<V2Models.StatusTracker>.Filter.Empty)
                .ToListAsync(cancellationToken);

        async Task<List<Buildings>> IV2Context.GetBuildingsRecordsAsync(CancellationToken cancellationToken)
        {
            var buildings = await _dmsDatabase.GetCollection<V2Models.Buildings>("buildings")
                .Find(Builders<V2Models.Buildings>.Filter.Empty)
                .ToListAsync(cancellationToken);

            await PopulateBuildingTypesAsync(buildings, cancellationToken);
            return buildings;
        }

        async Task<Buildings?> IV2Context.GetBuildingRecordAsync(string id, CancellationToken cancellationToken)
        {
            var building = await _dmsDatabase.GetCollection<V2Models.Buildings>("buildings")
                .Find(Builders<V2Models.Buildings>.Filter.Eq(x => x.Id, id))
                .FirstOrDefaultAsync(cancellationToken);

            if (building is not null)
            {
                await PopulateBuildingTypesAsync([building], cancellationToken);
            }

            return building;
        }

        private async Task PopulateBuildingTypesAsync(
            IReadOnlyCollection<V2Models.Buildings> buildings,
            CancellationToken cancellationToken)
        {
            var buildingTypeIds = buildings
                .SelectMany(building => building.BuildingTypeIds)
                .Where(id => !string.IsNullOrWhiteSpace(id))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            if (buildingTypeIds.Count == 0)
            {
                return;
            }

            var buildingTypes = await _dmsDatabase.GetCollection<V2Models.BuildingTypes>("buildingTypes")
                .Find(Builders<V2Models.BuildingTypes>.Filter.In(type => type.Id, buildingTypeIds))
                .ToListAsync(cancellationToken);
            var buildingTypesById = buildingTypes
                .Where(type => !string.IsNullOrWhiteSpace(type.Id))
                .ToDictionary(type => type.Id!, StringComparer.OrdinalIgnoreCase);

            foreach (var building in buildings)
            {
                building.BuildingTypes = building.BuildingTypeIds
                    .Where(buildingTypesById.ContainsKey)
                    .Select(id => buildingTypesById[id])
                    .ToList();
            }
        }

        Task<List<BuildingTypes>> IV2Context.GetBuildingTypesRecordsAsync(CancellationToken cancellationToken) =>
            _dmsDatabase.GetCollection<V2Models.BuildingTypes>("buildingTypes")
                .Find(Builders<V2Models.BuildingTypes>.Filter.Empty)
                .ToListAsync(cancellationToken);

        Task<List<V2Models.CallerDetails>> IV2Context.GetCallerDetailsRecordsAsync(CancellationToken cancellationToken) =>
            _dmsDatabase.GetCollection<V2Models.CallerDetails>("callerdetails")
                .Find(Builders<V2Models.CallerDetails>.Filter.Empty)
                .ToListAsync(cancellationToken);

        Task<List<Floors>> IV2Context.GetFloorsRecordsAsync(CancellationToken cancellationToken) =>
            _dmsDatabase.GetCollection<V2Models.Floors>("floors")
                .Find(Builders<V2Models.Floors>.Filter.Empty)
                .ToListAsync(cancellationToken);

        Task<List<Rooms>> IV2Context.GetRoomsRecordsAsync(CancellationToken cancellationToken) =>
            _dmsDatabase.GetCollection<V2Models.Rooms>("rooms")
                .Find(Builders<V2Models.Rooms>.Filter.Empty)
                .ToListAsync(cancellationToken);
    }
}

