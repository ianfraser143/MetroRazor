using BlazorApp.Api.Bus;
using BlazorApp.Application.Validators;
using LiteBus;
using Mapster;
using MapsterMapper;
using Microsoft.Extensions.DependencyInjection;
using AppCmdV1 = BlazorApp.Application.Commands.v1;
using AppCmdV2 = BlazorApp.Application.Commands.v2;
using AppQryV1 = BlazorApp.Application.Queries.v1;
using AppQryV2 = BlazorApp.Application.Queries.v2;
using AppSrvV1 = BlazorApp.Application.Services.v1;
using AppSrvV2 = BlazorApp.Application.Services.v2;
using HandlersV1 = BlazorApp.Application.Handlers.v1;
using HandlersV2 = BlazorApp.Application.Handlers.v2;
using IntSrvV1 = BlazorApp.Application.Common.v1.Interfaces.Services;
using IntSrvV2 = BlazorApp.Application.Common.v2.Interfaces.Services;
using ModelsV1 = BlazorApp.Domain.Models.v1;
using ModelsV2 = BlazorApp.Domain.Models.v2;
using ProfilesV1 = BlazorApp.Application.MappingProfiles.v1;

namespace BlazorApp.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            // LiteBus CQRS
            services.AddScoped<ILiteBus, SimpleLiteBus>();

            // Mapster configuration
            var config = TypeAdapterConfig.GlobalSettings;
            config.Scan(typeof(ProfilesV1.NimsMappingConfig).Assembly);
            services.AddSingleton(config);
            services.AddScoped<IMapper, ServiceMapper>();

            // Domain Services
            services.AddScoped<AppSrvV2.IncidentManagementService>();
            services.AddScoped<AppSrvV2.IncidentWorkflowService>();
            services.AddScoped<AppSrvV2.ResourceAssignmentService>();
            services.AddScoped<AppSrvV2.StatusTrackingService>();
            services.AddScoped<AppSrvV2.LiveSceneService>();
            services.AddScoped<IntSrvV2.ILiveSceneService, AppSrvV2.LiveSceneService>();
            services.AddScoped<IncidentValidator>();
            services.AddScoped<StatusValidator>();

            #region V1AddScope 
            services.AddScoped<IntSrvV1.INimsService, AppSrvV1.NimsService>();
            services.AddScoped<IntSrvV1.INimscategorysService, AppSrvV1.NimscategorysService>();
            services.AddScoped<IntSrvV1.INimstypesService, AppSrvV1.NimstypesService>();
            services.AddScoped<IntSrvV1.IActivitysService, AppSrvV1.ActivitysService>();
            services.AddScoped<IntSrvV1.IActivityTracksService, AppSrvV1.ActivityTracksService>();
            services.AddScoped<IntSrvV1.IAgencysService, AppSrvV1.AgencysService>();
            services.AddScoped<IntSrvV1.IBranchsService, AppSrvV1.BranchsService>();
            services.AddScoped<IntSrvV1.IBuildingsService, AppSrvV1.BuildingsService>();
            services.AddScoped<IntSrvV1.IBuildingTypesService, AppSrvV1.BuildingTypesService>();
            services.AddScoped<IntSrvV1.IEventsService, AppSrvV1.EventsService>();
            services.AddScoped<IntSrvV1.IFloorsService, AppSrvV1.FloorsService>();
            services.AddScoped<IntSrvV1.INotesService, AppSrvV1.NotesService>();
            services.AddScoped<IntSrvV1.IRespondentsService, AppSrvV1.RespondentsService>();
            services.AddScoped<IntSrvV1.IRoomsService, AppSrvV1.RoomsService>();
            services.AddScoped<IntSrvV1.IStatusOptionsService, AppSrvV1.StatusOptionsService>();
            services.AddScoped<IntSrvV1.ISuitesService, AppSrvV1.SuitesService>();
            #endregion

            #region V1AddTransient 
            // Activitys CQRS Handlers
            services.AddTransient<IQueryHandler<AppQryV1.GetAllActivitysQuery, List<ModelsV1.Activitys>>, HandlersV1.GetAllActivitysQueryHandler>();
            services.AddTransient<IQueryHandler<AppQryV1.GetActivitysByIdQuery, ModelsV1.Activitys?>, HandlersV1.GetActivitysByIdQueryHandler>();
            services.AddTransient<ICommandHandler<AppCmdV1.CreateActivitysCommand>, HandlersV1.CreateActivitysCommandHandler>();
            services.AddTransient<ICommandHandler<AppCmdV1.UpdateActivitysCommand>, HandlersV1.UpdateActivitysCommandHandler>();
            services.AddTransient<ICommandHandler<AppCmdV1.DeleteActivitysCommand>, HandlersV1.DeleteActivitysCommandHandler>();


            // ActivityTracks CQRS Handlers
            services.AddTransient<IQueryHandler<AppQryV1.GetAllActivityTracksQuery, List<ModelsV1.ActivityTracks>>, HandlersV1.GetAllActivityTracksQueryHandler>();
            services.AddTransient<IQueryHandler<AppQryV1.GetActivityTracksByIdQuery, ModelsV1.ActivityTracks?>, HandlersV1.GetActivityTracksByIdQueryHandler>();
            services.AddTransient<ICommandHandler<AppCmdV1.CreateActivityTracksCommand>, HandlersV1.CreateActivityTracksCommandHandler>();
            services.AddTransient<ICommandHandler<AppCmdV1.UpdateActivityTracksCommand>, HandlersV1.UpdateActivityTracksCommandHandler>();
            services.AddTransient<ICommandHandler<AppCmdV1.DeleteActivityTracksCommand>, HandlersV1.DeleteActivityTracksCommandHandler>();


            // Agencys CQRS Handlers
            services.AddTransient<IQueryHandler<AppQryV1.GetAllAgencysQuery, List<ModelsV1.Agencys>>, HandlersV1.GetAllAgencysQueryHandler>();
            services.AddTransient<IQueryHandler<AppQryV1.GetAgencysByIdQuery, ModelsV1.Agencys?>, HandlersV1.GetAgencysByIdQueryHandler>();
            services.AddTransient<ICommandHandler<AppCmdV1.CreateAgencysCommand>, HandlersV1.CreateAgencysCommandHandler>();
            services.AddTransient<ICommandHandler<AppCmdV1.UpdateAgencysCommand>, HandlersV1.UpdateAgencysCommandHandler>();
            services.AddTransient<ICommandHandler<AppCmdV1.DeleteAgencysCommand>, HandlersV1.DeleteAgencysCommandHandler>();


            // Branchs CQRS Handlers
            services.AddTransient<IQueryHandler<AppQryV1.GetAllBranchsQuery, List<ModelsV1.Branchs>>, HandlersV1.GetAllBranchsQueryHandler>();
            services.AddTransient<IQueryHandler<AppQryV1.GetBranchsByIdQuery, ModelsV1.Branchs?>, HandlersV1.GetBranchsByIdQueryHandler>();
            services.AddTransient<ICommandHandler<AppCmdV1.CreateBranchsCommand>, HandlersV1.CreateBranchsCommandHandler>();
            services.AddTransient<ICommandHandler<AppCmdV1.UpdateBranchsCommand>, HandlersV1.UpdateBranchsCommandHandler>();
            services.AddTransient<ICommandHandler<AppCmdV1.DeleteBranchsCommand>, HandlersV1.DeleteBranchsCommandHandler>();

            // Buildings CQRS Handlers
            services.AddTransient<IQueryHandler<AppQryV1.GetAllBuildingsQuery, List<ModelsV1.Buildings>>, HandlersV1.GetAllBuildingsQueryHandler>();
            services.AddTransient<IQueryHandler<AppQryV1.GetBuildingsByIdQuery, ModelsV1.Buildings?>, HandlersV1.GetBuildingsByIdQueryHandler>();
            services.AddTransient<ICommandHandler<AppCmdV1.CreateBuildingsCommand>, HandlersV1.CreateBuildingsCommandHandler>();
            services.AddTransient<ICommandHandler<AppCmdV1.UpdateBuildingsCommand>, HandlersV1.UpdateBuildingsCommandHandler>();
            services.AddTransient<ICommandHandler<AppCmdV1.DeleteBuildingsCommand>, HandlersV1.DeleteBuildingsCommandHandler>();

            // BuildingTypes CQRS Handlers
            services.AddTransient<IQueryHandler<AppQryV1.GetAllBuildingTypesQuery, List<ModelsV1.BuildingTypes>>, HandlersV1.GetAllBuildingTypesQueryHandler>();
            services.AddTransient<IQueryHandler<AppQryV1.GetBuildingTypesByIdQuery, ModelsV1.BuildingTypes?>, HandlersV1.GetBuildingTypesByIdQueryHandler>();
            services.AddTransient<ICommandHandler<AppCmdV1.CreateBuildingTypesCommand>, HandlersV1.CreateBuildingTypesCommandHandler>();
            services.AddTransient<ICommandHandler<AppCmdV1.UpdateBuildingTypesCommand>, HandlersV1.UpdateBuildingTypesCommandHandler>();
            services.AddTransient<ICommandHandler<AppCmdV1.DeleteBuildingTypesCommand>, HandlersV1.DeleteBuildingTypesCommandHandler>();

            // Events CQRS Handlers
            services.AddTransient<IQueryHandler<AppQryV1.GetAllEventsQuery, List<ModelsV1.Events>>, HandlersV1.GetAllEventsQueryHandler>();
            services.AddTransient<IQueryHandler<AppQryV1.GetEventsByIdQuery, ModelsV1.Events?>, HandlersV1.GetEventsByIdQueryHandler>();
            services.AddTransient<ICommandHandler<AppCmdV1.CreateEventsCommand>, HandlersV1.CreateEventsCommandHandler>();
            services.AddTransient<ICommandHandler<AppCmdV1.UpdateEventsCommand>, HandlersV1.UpdateEventsCommandHandler>();
            services.AddTransient<ICommandHandler<AppCmdV1.DeleteEventsCommand>, HandlersV1.DeleteEventsCommandHandler>();

            // Floors CQRS Handlers
            services.AddTransient<IQueryHandler<AppQryV1.GetAllFloorsQuery, List<ModelsV1.Floors>>, HandlersV1.GetAllFloorsQueryHandler>();
            services.AddTransient<IQueryHandler<AppQryV1.GetFloorsByIdQuery, ModelsV1.Floors?>, HandlersV1.GetFloorsByIdQueryHandler>();
            services.AddTransient<ICommandHandler<AppCmdV1.CreateFloorsCommand>, HandlersV1.CreateFloorsCommandHandler>();
            services.AddTransient<ICommandHandler<AppCmdV1.UpdateFloorsCommand>, HandlersV1.UpdateFloorsCommandHandler>();
            services.AddTransient<ICommandHandler<AppCmdV1.DeleteFloorsCommand>, HandlersV1.DeleteFloorsCommandHandler>();

            //// NIMS CQRS Handlers
            //services.AddTransient<IQueryHandler<GetAllNimsQuery, List<Nims>>, GetAllNimsQueryHandler>();
            //services.AddTransient<IQueryHandler<GetNimsByIdQuery, Nims?>, GetNimsByIdQueryHandler>();
            //services.AddTransient<ICommandHandler<CreateNimsCommand>, CreateNimsCommandHandler>();
            //services.AddTransient<ICommandHandler<UpdateNimsCommand>, UpdateNimsCommandHandler>();
            //services.AddTransient<ICommandHandler<DeleteNimsCommand>, DeleteNimsCommandHandler>();

            // Nimscategorys CQRS Handlers
            services.AddTransient<IQueryHandler<AppQryV1.GetAllNimscategorysQuery, List<ModelsV1.Nimscategorys>>, HandlersV1.GetAllNimscategorysQueryHandler>();
            services.AddTransient<IQueryHandler<AppQryV1.GetNimscategorysByIdQuery, ModelsV1.Nimscategorys?>, HandlersV1.GetNimscategorysByIdQueryHandler>();
            services.AddTransient<ICommandHandler<AppCmdV1.CreateNimscategorysCommand>, HandlersV1.CreateNimscategorysCommandHandler>();
            services.AddTransient<ICommandHandler<AppCmdV1.UpdateNimscategorysCommand>, HandlersV1.UpdateNimscategorysCommandHandler>();
            services.AddTransient<ICommandHandler<AppCmdV1.DeleteNimscategorysCommand>, HandlersV1.DeleteNimscategorysCommandHandler>();

            // Nimstypes CQRS Handlers
            services.AddTransient<IQueryHandler<AppQryV1.GetAllNimstypesQuery, List<ModelsV1.Nimstypes>>, HandlersV1.GetAllNimstypesQueryHandler>();
            services.AddTransient<IQueryHandler<AppQryV1.GetNimstypesByIdQuery, ModelsV1.Nimstypes?>, HandlersV1.GetNimstypesByIdQueryHandler>();
            services.AddTransient<ICommandHandler<AppCmdV1.CreateNimstypesCommand>, HandlersV1.CreateNimstypesCommandHandler>();
            services.AddTransient<ICommandHandler<AppCmdV1.UpdateNimstypesCommand>, HandlersV1.UpdateNimstypesCommandHandler>();
            services.AddTransient<ICommandHandler<AppCmdV1.DeleteNimstypesCommand>, HandlersV1.DeleteNimstypesCommandHandler>();

            // Respondents CQRS Handlers
            services.AddTransient<IQueryHandler<AppQryV1.GetAllRespondentsQuery, List<ModelsV1.Respondents>>, HandlersV1.GetAllRespondentsQueryHandler>();
            services.AddTransient<IQueryHandler<AppQryV1.GetRespondentsByIdQuery, ModelsV1.Respondents?>, HandlersV1.GetRespondentsByIdQueryHandler>();
            services.AddTransient<ICommandHandler<AppCmdV1.CreateRespondentsCommand>, HandlersV1.CreateRespondentsCommandHandler>();
            services.AddTransient<ICommandHandler<AppCmdV1.UpdateRespondentsCommand>, HandlersV1.UpdateRespondentsCommandHandler>();
            services.AddTransient<ICommandHandler<AppCmdV1.DeleteRespondentsCommand>, HandlersV1.DeleteRespondentsCommandHandler>();

            // Rooms CQRS Handlers
            services.AddTransient<IQueryHandler<AppQryV1.GetAllRoomsQuery, List<ModelsV1.Rooms>>, HandlersV1.GetAllRoomsQueryHandler>();
            services.AddTransient<IQueryHandler<AppQryV1.GetRoomsByIdQuery, ModelsV1.Rooms?>, HandlersV1.GetRoomsByIdQueryHandler>();
            services.AddTransient<ICommandHandler<AppCmdV1.CreateRoomsCommand>, HandlersV1.CreateRoomsCommandHandler>();
            services.AddTransient<ICommandHandler<AppCmdV1.UpdateRoomsCommand>, HandlersV1.UpdateRoomsCommandHandler>();
            services.AddTransient<ICommandHandler<AppCmdV1.DeleteRoomsCommand>, HandlersV1.DeleteRoomsCommandHandler>();

            // StatusOptions CQRS Handlers
            services.AddTransient<IQueryHandler<AppQryV1.GetAllStatusOptionsQuery, List<ModelsV1.StatusOptions>>, HandlersV1.GetAllStatusOptionsQueryHandler>();
            services.AddTransient<IQueryHandler<AppQryV1.GetStatusOptionsByIdQuery, ModelsV1.StatusOptions?>, HandlersV1.GetStatusOptionsByIdQueryHandler>();
            services.AddTransient<ICommandHandler<AppCmdV1.CreateStatusOptionsCommand>, HandlersV1.CreateStatusOptionsCommandHandler>();
            services.AddTransient<ICommandHandler<AppCmdV1.UpdateStatusOptionsCommand>, HandlersV1.UpdateStatusOptionsCommandHandler>();
            services.AddTransient<ICommandHandler<AppCmdV1.DeleteStatusOptionsCommand>, HandlersV1.DeleteStatusOptionsCommandHandler>();

            // Suites CQRS Handlers
            services.AddTransient<IQueryHandler<AppQryV1.GetAllSuitesQuery, List<ModelsV1.Suites>>, HandlersV1.GetAllSuitesQueryHandler>();
            services.AddTransient<IQueryHandler<AppQryV1.GetSuitesByIdQuery, ModelsV1.Suites?>, HandlersV1.GetSuitesByIdQueryHandler>();
            services.AddTransient<ICommandHandler<AppCmdV1.CreateSuitesCommand>, HandlersV1.CreateSuitesCommandHandler>();
            services.AddTransient<ICommandHandler<AppCmdV1.UpdateSuitesCommand>, HandlersV1.UpdateSuitesCommandHandler>();
            services.AddTransient<ICommandHandler<AppCmdV1.DeleteSuitesCommand>, HandlersV1.DeleteSuitesCommandHandler>();


            // NIMS CQRS Handlers
            services.AddTransient<IQueryHandler<AppQryV1.GetAllNimsQuery, List<ModelsV1.Nims>>, HandlersV1.GetAllNimsQueryHandler>();
            services.AddTransient<IQueryHandler<AppQryV1.GetNimsByIdQuery, ModelsV1.Nims?>, HandlersV1.GetNimsByIdQueryHandler>();
            services.AddTransient<ICommandHandler<AppCmdV1.CreateNimsCommand>, HandlersV1.CreateNimsCommandHandler>();
            services.AddTransient<ICommandHandler<AppCmdV1.UpdateNimsCommand>, HandlersV1.UpdateNimsCommandHandler>();
            services.AddTransient<ICommandHandler<AppCmdV1.DeleteNimsCommand>, HandlersV1.DeleteNimsCommandHandler>();

            // Note CQRS Handlers
            services.AddTransient<IQueryHandler<AppQryV1.GetAllNoteQuery, List<ModelsV1.Notes>>, HandlersV1.GetAllNoteQueryHandler>();
            services.AddTransient<IQueryHandler<AppQryV1.GetNoteByIdQuery, ModelsV1.Notes?>, HandlersV1.GetNoteByIdQueryHandler>();
            services.AddTransient<ICommandHandler<AppCmdV1.CreateNoteCommand>, HandlersV1.CreateNoteCommandHandler>();
            services.AddTransient<ICommandHandler<AppCmdV1.UpdateNoteCommand>, HandlersV1.UpdateNoteCommandHandler>();
            services.AddTransient<ICommandHandler<AppCmdV1.DeleteNoteCommand>, HandlersV1.DeleteNoteCommandHandler>();
            #endregion



            #region V2AddScope 
            //V2
            //



            services.AddScoped<IntSrvV2.IActivitesService, AppSrvV2.ActivitesService>();
            services.AddScoped<IntSrvV2.IAgenciesService, AppSrvV2.AgenciesService>();
            services.AddScoped<IntSrvV2.IAgenciesResourcesService, AppSrvV2.AgenciesResourcesService>();
            services.AddScoped<IntSrvV2.IAppAccountsService, AppSrvV2.AppAccountsService>();
            services.AddScoped<IntSrvV2.IAreaStatusService, AppSrvV2.AreaStatusService>();
            services.AddScoped<IntSrvV2.IBuildingsService, AppSrvV2.BuildingsService>();
            services.AddScoped<IntSrvV2.IBuildingTypesService, AppSrvV2.BuildingTypesService>();
            services.AddScoped<IntSrvV2.ICallerDetailsService, AppSrvV2.CallerDetailsService>();
            services.AddScoped<IntSrvV2.ICommentsService, AppSrvV2.CommentsService>();
            services.AddScoped<IntSrvV2.IDispatchService, AppSrvV2.DispatchService>();
            services.AddScoped<IntSrvV2.IFloorsService, AppSrvV2.FloorsService>();
            services.AddScoped<IntSrvV2.IIncidentsService, AppSrvV2.IncidentsService>();
            services.AddScoped<IntSrvV2.INFIRSService, AppSrvV2.NFIRSService>();
            services.AddScoped<IntSrvV2.ITenantsService, AppSrvV2.TenantsService>();
            services.AddScoped<IntSrvV2.IRecordStatusService, AppSrvV2.RecordStatusService>();
            services.AddScoped<IntSrvV2.IResourceTrackerService, AppSrvV2.ResourceTrackerService>();
            services.AddScoped<IntSrvV2.IRoomsService, AppSrvV2.RoomsService>();
            services.AddScoped<IntSrvV2.IStatusTrackerService, AppSrvV2.StatusTrackerService>();


            #endregion



            #region V2AddTransient 
            //V2
            // Note CallerDetails Handlers
            //services.AddTransient<IQueryHandler<AppQryV2.GetAllCallerDetailsQuery, List<ModelsV2.CallerDetails>>, HandlersV2.   GetAllCallerDetailsQueryHandler>();
            //services.AddTransient<IQueryHandler<AppQryV2.GetCallerDetailsByIdQuery, ModelsV2.CallerDetails?>, HandlersV2.GetCallerDetailsByIdQueryHandler>();
            //services.AddTransient<ICommandHandler<AppCmdV2.CreateCallerDetailsCommand>, HandlersV2.CreateCallerDetailsCommandHandler>();
            //services.AddTransient<ICommandHandler<AppCmdV2.UpdateCallerDetailsCommand>, HandlersV2.UpdateCallerDetailsCommandHandler>();
            //services.AddTransient<ICommandHandler<AppCmdV2.DeleteCallerDetailsCommand>, HandlersV2.DeleteCallerDetailsCommandHandler>();


            // Note Activites Handlers
            services.AddTransient<IQueryHandler<AppQryV2.GetAllActivitesQuery, List<ModelsV2.Activites>>, HandlersV2.GetAllActivitesQueryHandler>();
            services.AddTransient<IQueryHandler<AppQryV2.GetActivitesByIdQuery, ModelsV2.Activites?>, HandlersV2.GetActivitesByIdQueryHandler>();
            services.AddTransient<ICommandHandler<AppCmdV2.CreateActivitesCommand>, HandlersV2.CreateActivitesCommandHandler>();
            services.AddTransient<ICommandHandler<AppCmdV2.UpdateActivitesCommand>, HandlersV2.UpdateActivitesCommandHandler>();
            services.AddTransient<ICommandHandler<AppCmdV2.DeleteActivitesCommand>, HandlersV2.DeleteActivitesCommandHandler>();

            // Note Agencies Handlers
            services.AddTransient<IQueryHandler<AppQryV2.GetAllAgenciesQuery, List<ModelsV2.Agencies>>, HandlersV2.GetAllAgenciesQueryHandler>();
            services.AddTransient<IQueryHandler<AppQryV2.GetAgenciesByIdQuery, ModelsV2.Agencies?>, HandlersV2.GetAgenciesByIdQueryHandler>();
            services.AddTransient<ICommandHandler<AppCmdV2.CreateAgenciesCommand>, HandlersV2.CreateAgenciesCommandHandler>();
            services.AddTransient<ICommandHandler<AppCmdV2.UpdateAgenciesCommand>, HandlersV2.UpdateAgenciesCommandHandler>();
            services.AddTransient<ICommandHandler<AppCmdV2.DeleteAgenciesCommand>, HandlersV2.DeleteAgenciesCommandHandler>();

            // Note AgenciesResources Handlers
            services.AddTransient<IQueryHandler<AppQryV2.GetAllAgenciesResourcesQuery, List<ModelsV2.AgenciesResources>>, HandlersV2.GetAllAgenciesResourcesQueryHandler>();
            services.AddTransient<IQueryHandler<AppQryV2.GetAgenciesResourcesByIdQuery, ModelsV2.AgenciesResources?>, HandlersV2.GetAgenciesResourcesByIdQueryHandler>();
            services.AddTransient<ICommandHandler<AppCmdV2.CreateAgenciesResourcesCommand>, HandlersV2.CreateAgenciesResourcesCommandHandler>();
            services.AddTransient<ICommandHandler<AppCmdV2.UpdateAgenciesResourcesCommand>, HandlersV2.UpdateAgenciesResourcesCommandHandler>();
            services.AddTransient<ICommandHandler<AppCmdV2.DeleteAgenciesResourcesCommand>, HandlersV2.DeleteAgenciesResourcesCommandHandler>();

            // Note AppAccounts Handlers
            services.AddTransient<IQueryHandler<AppQryV2.GetAllAppAccountsQuery, List<ModelsV2.AppAccounts>>, HandlersV2.GetAllAppAccountsQueryHandler>();
            services.AddTransient<IQueryHandler<AppQryV2.GetAppAccountsByIdQuery, ModelsV2.AppAccounts?>, HandlersV2.GetAppAccountsByIdQueryHandler>();
            services.AddTransient<ICommandHandler<AppCmdV2.CreateAppAccountsCommand>, HandlersV2.CreateAppAccountsCommandHandler>();
            services.AddTransient<ICommandHandler<AppCmdV2.UpdateAppAccountsCommand>, HandlersV2.UpdateAppAccountsCommandHandler>();
            services.AddTransient<ICommandHandler<AppCmdV2.DeleteAppAccountsCommand>, HandlersV2.DeleteAppAccountsCommandHandler>();

            // Note AreaStatus Handlers
            services.AddTransient<IQueryHandler<AppQryV2.GetAllAreaStatusQuery, List<ModelsV2.AreaStatus>>, HandlersV2.GetAllAreaStatusQueryHandler>();
            services.AddTransient<IQueryHandler<AppQryV2.GetAreaStatusByIdQuery, ModelsV2.AreaStatus?>, HandlersV2.GetAreaStatusByIdQueryHandler>();
            services.AddTransient<ICommandHandler<AppCmdV2.CreateAreaStatusCommand>, HandlersV2.CreateAreaStatusCommandHandler>();
            services.AddTransient<ICommandHandler<AppCmdV2.UpdateAreaStatusCommand>, HandlersV2.UpdateAreaStatusCommandHandler>();
            services.AddTransient<ICommandHandler<AppCmdV2.DeleteAreaStatusCommand>, HandlersV2.DeleteAreaStatusCommandHandler>();

            // Note Buildings Handlers
            services.AddTransient<IQueryHandler<AppQryV2.GetAllBuildingsQuery, List<ModelsV2.Buildings>>, HandlersV2.GetAllBuildingsQueryHandler>();
            services.AddTransient<IQueryHandler<AppQryV2.GetBuildingsByIdQuery, ModelsV2.Buildings?>, HandlersV2.GetBuildingsByIdQueryHandler>();
            services.AddTransient<ICommandHandler<AppCmdV2.CreateBuildingsCommand>, HandlersV2.CreateBuildingsCommandHandler>();
            services.AddTransient<ICommandHandler<AppCmdV2.UpdateBuildingsCommand>, HandlersV2.UpdateBuildingsCommandHandler>();
            services.AddTransient<ICommandHandler<AppCmdV2.DeleteBuildingsCommand>, HandlersV2.DeleteBuildingsCommandHandler>();

            // Note BuildingTypes Handlers
            services.AddTransient<IQueryHandler<AppQryV2.GetAllBuildingTypesQuery, List<ModelsV2.BuildingTypes>>, HandlersV2.GetAllBuildingTypesQueryHandler>();
            services.AddTransient<IQueryHandler<AppQryV2.GetBuildingTypesByIdQuery, ModelsV2.BuildingTypes?>, HandlersV2.GetBuildingTypesByIdQueryHandler>();
            services.AddTransient<ICommandHandler<AppCmdV2.CreateBuildingTypesCommand>, HandlersV2.CreateBuildingTypesCommandHandler>();
            services.AddTransient<ICommandHandler<AppCmdV2.UpdateBuildingTypesCommand>, HandlersV2.UpdateBuildingTypesCommandHandler>();
            services.AddTransient<ICommandHandler<AppCmdV2.DeleteBuildingTypesCommand>, HandlersV2.DeleteBuildingTypesCommandHandler>();

            // Note CallerDetails Handlers
            services.AddTransient<IQueryHandler<AppQryV2.GetAllCallerDetailsQuery, List<ModelsV2.CallerDetails>>, HandlersV2.GetAllCallerDetailsQueryHandler>();
            services.AddTransient<IQueryHandler<AppQryV2.GetCallerDetailsByIdQuery, ModelsV2.CallerDetails?>, HandlersV2.GetCallerDetailsByIdQueryHandler>();
            services.AddTransient<ICommandHandler<AppCmdV2.CreateCallerDetailsCommand>, HandlersV2.CreateCallerDetailsCommandHandler>();
            services.AddTransient<ICommandHandler<AppCmdV2.UpdateCallerDetailsCommand>, HandlersV2.UpdateCallerDetailsCommandHandler>();
            services.AddTransient<ICommandHandler<AppCmdV2.DeleteCallerDetailsCommand>, HandlersV2.DeleteCallerDetailsCommandHandler>();

            // Note Comments Handlers
            services.AddTransient<IQueryHandler<AppQryV2.GetAllCommentsQuery, List<ModelsV2.Comments>>, HandlersV2.GetAllCommentsQueryHandler>();
            services.AddTransient<IQueryHandler<AppQryV2.GetCommentsByIdQuery, ModelsV2.Comments?>, HandlersV2.GetCommentsByIdQueryHandler>();
            services.AddTransient<ICommandHandler<AppCmdV2.CreateCommentsCommand>, HandlersV2.CreateCommentsCommandHandler>();
            services.AddTransient<ICommandHandler<AppCmdV2.UpdateCommentsCommand>, HandlersV2.UpdateCommentsCommandHandler>();
            services.AddTransient<ICommandHandler<AppCmdV2.DeleteCommentsCommand>, HandlersV2.DeleteCommentsCommandHandler>();

            // Note Dispatch Handlers
            services.AddTransient<IQueryHandler<AppQryV2.GetAllDispatchQuery, List<ModelsV2.Dispatch>>, HandlersV2.GetAllDispatchQueryHandler>();
            services.AddTransient<IQueryHandler<AppQryV2.GetDispatchByIdQuery, ModelsV2.Dispatch?>, HandlersV2.GetDispatchByIdQueryHandler>();
            services.AddTransient<ICommandHandler<AppCmdV2.CreateDispatchCommand>, HandlersV2.CreateDispatchCommandHandler>();
            services.AddTransient<ICommandHandler<AppCmdV2.UpdateDispatchCommand>, HandlersV2.UpdateDispatchCommandHandler>();
            services.AddTransient<ICommandHandler<AppCmdV2.DeleteDispatchCommand>, HandlersV2.DeleteDispatchCommandHandler>();

            // Note Floors Handlers
            services.AddTransient<IQueryHandler<AppQryV2.GetAllFloorsQuery, List<ModelsV2.Floors>>, HandlersV2.GetAllFloorsQueryHandler>();
            services.AddTransient<IQueryHandler<AppQryV2.GetFloorsByIdQuery, ModelsV2.Floors?>, HandlersV2.GetFloorsByIdQueryHandler>();
            services.AddTransient<ICommandHandler<AppCmdV2.CreateFloorsCommand>, HandlersV2.CreateFloorsCommandHandler>();
            services.AddTransient<ICommandHandler<AppCmdV2.UpdateFloorsCommand>, HandlersV2.UpdateFloorsCommandHandler>();
            services.AddTransient<ICommandHandler<AppCmdV2.DeleteFloorsCommand>, HandlersV2.DeleteFloorsCommandHandler>();

            // Note Incidents Handlers
            services.AddTransient<IQueryHandler<AppQryV2.GetAllIncidentsQuery, List<ModelsV2.Incidents>>, HandlersV2.GetAllIncidentsQueryHandler>();
            services.AddTransient<IQueryHandler<AppQryV2.GetIncidentsByIdQuery, ModelsV2.Incidents?>, HandlersV2.GetIncidentsByIdQueryHandler>();
            services.AddTransient<ICommandHandler<AppCmdV2.CreateIncidentsCommand>, HandlersV2.CreateIncidentsCommandHandler>();
            services.AddTransient<ICommandHandler<AppCmdV2.UpdateIncidentsCommand>, HandlersV2.UpdateIncidentsCommandHandler>();
            services.AddTransient<ICommandHandler<AppCmdV2.DeleteIncidentsCommand>, HandlersV2.DeleteIncidentsCommandHandler>();

            // Note NFIRS Handlers
            services.AddTransient<IQueryHandler<AppQryV2.GetAllNFIRSQuery, List<ModelsV2.NFIRS>>, HandlersV2.GetAllNFIRSQueryHandler>();
            services.AddTransient<IQueryHandler<AppQryV2.GetNFIRSByIdQuery, ModelsV2.NFIRS?>, HandlersV2.GetNFIRSByIdQueryHandler>();
            services.AddTransient<ICommandHandler<AppCmdV2.CreateNFIRSCommand>, HandlersV2.CreateNFIRSCommandHandler>();
            services.AddTransient<ICommandHandler<AppCmdV2.UpdateNFIRSCommand>, HandlersV2.UpdateNFIRSCommandHandler>();
            services.AddTransient<ICommandHandler<AppCmdV2.DeleteNFIRSCommand>, HandlersV2.DeleteNFIRSCommandHandler>();

            // Note Tenants Handlers
            services.AddTransient<IQueryHandler<AppQryV2.GetAllTenantsQuery, List<ModelsV2.Tenants>>, HandlersV2.GetAllTenantsQueryHandler>();
            services.AddTransient<IQueryHandler<AppQryV2.GetTenantsByIdQuery, ModelsV2.Tenants?>, HandlersV2.GetTenantsByIdQueryHandler>();
            services.AddTransient<ICommandHandler<AppCmdV2.CreateTenantsCommand>, HandlersV2.CreateTenantsCommandHandler>();
            services.AddTransient<ICommandHandler<AppCmdV2.UpdateTenantsCommand>, HandlersV2.UpdateTenantsCommandHandler>();
            services.AddTransient<ICommandHandler<AppCmdV2.DeleteTenantsCommand>, HandlersV2.DeleteTenantsCommandHandler>();

            // Note RecordStatus Handlers
            services.AddTransient<IQueryHandler<AppQryV2.GetAllRecordStatusQuery, List<ModelsV2.RecordStatus>>, HandlersV2.GetAllRecordStatusQueryHandler>();
            services.AddTransient<IQueryHandler<AppQryV2.GetRecordStatusByIdQuery, ModelsV2.RecordStatus?>, HandlersV2.GetRecordStatusByIdQueryHandler>();
            services.AddTransient<ICommandHandler<AppCmdV2.CreateRecordStatusCommand>, HandlersV2.CreateRecordStatusCommandHandler>();
            services.AddTransient<ICommandHandler<AppCmdV2.UpdateRecordStatusCommand>, HandlersV2.UpdateRecordStatusCommandHandler>();
            services.AddTransient<ICommandHandler<AppCmdV2.DeleteRecordStatusCommand>, HandlersV2.DeleteRecordStatusCommandHandler>();

            // Note ResourceTracker Handlers
            services.AddTransient<IQueryHandler<AppQryV2.GetAllResourceTrackerQuery, List<ModelsV2.ResourceTracker>>, HandlersV2.GetAllResourceTrackerQueryHandler>();
            services.AddTransient<IQueryHandler<AppQryV2.GetResourceTrackerByIdQuery, ModelsV2.ResourceTracker?>, HandlersV2.GetResourceTrackerByIdQueryHandler>();
            services.AddTransient<ICommandHandler<AppCmdV2.CreateResourceTrackerCommand>, HandlersV2.CreateResourceTrackerCommandHandler>();
            services.AddTransient<ICommandHandler<AppCmdV2.UpdateResourceTrackerCommand>, HandlersV2.UpdateResourceTrackerCommandHandler>();
            services.AddTransient<ICommandHandler<AppCmdV2.DeleteResourceTrackerCommand>, HandlersV2.DeleteResourceTrackerCommandHandler>();

            // Note Rooms Handlers
            services.AddTransient<IQueryHandler<AppQryV2.GetAllRoomsQuery, List<ModelsV2.Rooms>>, HandlersV2.GetAllRoomsQueryHandler>();
            services.AddTransient<IQueryHandler<AppQryV2.GetRoomsByIdQuery, ModelsV2.Rooms?>, HandlersV2.GetRoomsByIdQueryHandler>();
            services.AddTransient<ICommandHandler<AppCmdV2.CreateRoomsCommand>, HandlersV2.CreateRoomsCommandHandler>();
            services.AddTransient<ICommandHandler<AppCmdV2.UpdateRoomsCommand>, HandlersV2.UpdateRoomsCommandHandler>();
            services.AddTransient<ICommandHandler<AppCmdV2.DeleteRoomsCommand>, HandlersV2.DeleteRoomsCommandHandler>();

            // Note StatusTracker Handlers



            services.AddTransient<IQueryHandler<AppQryV2.GetAllStatusTrackerQuery, List<ModelsV2.StatusTracker>>, HandlersV2.GetAllStatusTrackerQueryHandler>();
            services.AddTransient<IQueryHandler<AppQryV2.GetStatusTrackerByIdQuery, ModelsV2.StatusTracker?>, HandlersV2.GetStatusTrackerByIdQueryHandler>();
            services.AddTransient<ICommandHandler<AppCmdV2.CreateStatusTrackerCommand>, HandlersV2.CreateStatusTrackerCommandHandler>();
            services.AddTransient<ICommandHandler<AppCmdV2.UpdateStatusTrackerCommand>, HandlersV2.UpdateStatusTrackerCommandHandler>();
            services.AddTransient<ICommandHandler<AppCmdV2.DeleteStatusTrackerCommand>, HandlersV2.DeleteStatusTrackerCommandHandler>();

            // DMS Repository CQRS Handlers
            services.AddTransient<IQueryHandler<AppQryV2.GetIncidentCatalogQuery, Models.v2.DMS.PagedResult<Models.v2.DMS.IncidentCatalogItemDto>>, HandlersV2.GetIncidentCatalogQueryHandler>();
            services.AddTransient<IQueryHandler<AppQryV2.GetIncidentCatalogByIdQuery, Models.v2.DMS.IncidentCatalogItemDto?>, HandlersV2.GetIncidentCatalogByIdQueryHandler>();
            services.AddTransient<IQueryHandler<AppQryV2.GetBuildingCatalogQuery, Models.v2.DMS.PagedResult<Models.v2.DMS.BuildingCatalogItemDto>>, HandlersV2.GetBuildingCatalogQueryHandler>();
            services.AddTransient<IQueryHandler<AppQryV2.GetResourceCatalogQuery, Models.v2.DMS.PagedResult<Models.v2.DMS.ResourceCatalogItemDto>>, HandlersV2.GetResourceCatalogQueryHandler>();
            services.AddTransient<IQueryHandler<AppQryV2.GetDmsStatusesQuery, List<ModelsV2.RecordStatus>>, HandlersV2.GetDmsStatusesQueryHandler>();
            services.AddTransient<IQueryHandler<AppQryV2.GetDmsCommentsByTargetQuery, List<ModelsV2.Comments>>, HandlersV2.GetDmsCommentsByTargetQueryHandler>();

            services.AddTransient<IQueryHandler<AppCmdV2.SubmitIncidentIntakeCommand, Models.v2.DMS.IncidentIntakeResultDto>, HandlersV2.SubmitIncidentIntakeCommandHandler>();
            services.AddTransient<IQueryHandler<AppCmdV2.CreateDmsActivityCommand, ModelsV2.Activites>, HandlersV2.CreateDmsActivityCommandHandler>();
            services.AddTransient<IQueryHandler<AppCmdV2.CreateIncidentWizardCommand, Models.v2.DMS.IncidentWizardResultDto>, HandlersV2.CreateIncidentWizardCommandHandler>();
            services.AddTransient<IQueryHandler<AppCmdV2.AssignDmsResourceCommand, bool>, HandlersV2.AssignDmsResourceCommandHandler>();
            services.AddTransient<IQueryHandler<AppCmdV2.UnassignDmsResourceCommand, bool>, HandlersV2.UnassignDmsResourceCommandHandler>();
            services.AddTransient<IQueryHandler<AppCmdV2.UpdateDmsStatusCommand, ModelsV2.RecordStatus>, HandlersV2.UpdateDmsStatusCommandHandler>();
            services.AddTransient<IQueryHandler<AppCmdV2.CreateDmsCommentCommand, ModelsV2.Comments>, HandlersV2.CreateDmsCommentCommandHandler>();
            services.AddTransient<IQueryHandler<AppCmdV2.UpdateDmsCommentCommand, ModelsV2.Comments?>, HandlersV2.UpdateDmsCommentCommandHandler>();
            services.AddTransient<IQueryHandler<AppCmdV2.DeleteDmsCommentCommand, bool>, HandlersV2.DeleteDmsCommentCommandHandler>();

            #endregion

            return services;
        }
    }
}
