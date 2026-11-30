using BlazorApp.Api.Bus;
using BlazorApp.Application.Commands.v1;
using BlazorApp.Application.Commands.v2;
using BlazorApp.Application.Common.v1.Interfaces.Services;
using BlazorApp.Application.Common.v2.Interfaces.Services;
using BlazorApp.Application.Handlers.v1;
using BlazorApp.Application.Handlers.v2;
using BlazorApp.Application.MappingProfiles.v1;
using BlazorApp.Application.MappingProfiles.v2;
using BlazorApp.Application.Queries.v1;
using BlazorApp.Application.Queries.v2;
using BlazorApp.Application.Services.v1;
using BlazorApp.Application.Services.v2;
using BlazorApp.Domain.Models.v1;
using BlazorApp.Domain.Models.v2;
using LiteBus;
using Mapster;
using MapsterMapper;
using Microsoft.Extensions.DependencyInjection;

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
            config.Scan(typeof(NimsMappingConfig).Assembly);
            services.AddSingleton(config);
            services.AddScoped<IMapper, ServiceMapper>();

            // Domain Services
            services.AddScoped<INimsService, NimsService>();
            services.AddScoped<INimscategorysService, NimscategorysService>();
            services.AddScoped<INimstypesService, NimstypesService>();
            services.AddScoped<IActivitysService, ActivitysService>();
            services.AddScoped<IActivityTracksService, ActivityTracksService>();
            services.AddScoped<IAgencysService, AgencysService>();
            services.AddScoped<IBranchsService, BranchsService>();
            services.AddScoped<IBuildingsService, BuildingsService>();
            services.AddScoped<IBuildingTypesService, BuildingTypesService>();
            services.AddScoped<IEventsService, EventsService>();
            services.AddScoped<IFloorsService, FloorsService>();
            services.AddScoped<INotesService, NotesService>();
            services.AddScoped<IRespondentsService, RespondentsService>();
            services.AddScoped<IRoomsService, RoomsService>();
            services.AddScoped<IStatusOptionsService, StatusOptionsService>();
            services.AddScoped<ISuitesService, SuitesService>();

            //V2
            services.AddScoped<ICallerDetailsService, CallerDetailsService>();



            // Activitys CQRS Handlers
            services.AddTransient<IQueryHandler<GetAllActivitysQuery, List<Activitys>>, GetAllActivitysQueryHandler>();
            services.AddTransient<IQueryHandler<GetActivitysByIdQuery, Activitys?>, GetActivitysByIdQueryHandler>();
            services.AddTransient<ICommandHandler<CreateActivitysCommand>, CreateActivitysCommandHandler>();
            services.AddTransient<ICommandHandler<UpdateActivitysCommand>, UpdateActivitysCommandHandler>();
            services.AddTransient<ICommandHandler<DeleteActivitysCommand>, DeleteActivitysCommandHandler>();


            // ActivityTracks CQRS Handlers
            services.AddTransient<IQueryHandler<GetAllActivityTracksQuery, List<ActivityTracks>>, GetAllActivityTracksQueryHandler>();
            services.AddTransient<IQueryHandler<GetActivityTracksByIdQuery, ActivityTracks?>, GetActivityTracksByIdQueryHandler>();
            services.AddTransient<ICommandHandler<CreateActivityTracksCommand>, CreateActivityTracksCommandHandler>();
            services.AddTransient<ICommandHandler<UpdateActivityTracksCommand>, UpdateActivityTracksCommandHandler>();
            services.AddTransient<ICommandHandler<DeleteActivityTracksCommand>, DeleteActivityTracksCommandHandler>();


            // Agencys CQRS Handlers
            services.AddTransient<IQueryHandler<GetAllAgencysQuery, List<Agencys>>, GetAllAgencysQueryHandler>();
            services.AddTransient<IQueryHandler<GetAgencysByIdQuery, Agencys?>, GetAgencysByIdQueryHandler>();
            services.AddTransient<ICommandHandler<CreateAgencysCommand>, CreateAgencysCommandHandler>();
            services.AddTransient<ICommandHandler<UpdateAgencysCommand>, UpdateAgencysCommandHandler>();
            services.AddTransient<ICommandHandler<DeleteAgencysCommand>, DeleteAgencysCommandHandler>();


            // Branchs CQRS Handlers
            services.AddTransient<IQueryHandler<GetAllBranchsQuery, List<Branchs>>, GetAllBranchsQueryHandler>();
            services.AddTransient<IQueryHandler<GetBranchsByIdQuery, Branchs?>, GetBranchsByIdQueryHandler>();
            services.AddTransient<ICommandHandler<CreateBranchsCommand>, CreateBranchsCommandHandler>();
            services.AddTransient<ICommandHandler<UpdateBranchsCommand>, UpdateBranchsCommandHandler>();
            services.AddTransient<ICommandHandler<DeleteBranchsCommand>, DeleteBranchsCommandHandler>();

            // Buildings CQRS Handlers
            services.AddTransient<IQueryHandler<GetAllBuildingsQuery, List<Buildings>>, GetAllBuildingsQueryHandler>();
            services.AddTransient<IQueryHandler<GetBuildingsByIdQuery, Buildings?>, GetBuildingsByIdQueryHandler>();
            services.AddTransient<ICommandHandler<CreateBuildingsCommand>, CreateBuildingsCommandHandler>();
            services.AddTransient<ICommandHandler<UpdateBuildingsCommand>, UpdateBuildingsCommandHandler>();
            services.AddTransient<ICommandHandler<DeleteBuildingsCommand>, DeleteBuildingsCommandHandler>();

            // BuildingTypes CQRS Handlers
            services.AddTransient<IQueryHandler<GetAllBuildingTypesQuery, List<BuildingTypes>>, GetAllBuildingTypesQueryHandler>();
            services.AddTransient<IQueryHandler<GetBuildingTypesByIdQuery, BuildingTypes?>, GetBuildingTypesByIdQueryHandler>();
            services.AddTransient<ICommandHandler<CreateBuildingTypesCommand>, CreateBuildingTypesCommandHandler>();
            services.AddTransient<ICommandHandler<UpdateBuildingTypesCommand>, UpdateBuildingTypesCommandHandler>();
            services.AddTransient<ICommandHandler<DeleteBuildingTypesCommand>, DeleteBuildingTypesCommandHandler>();

            // Events CQRS Handlers
            services.AddTransient<IQueryHandler<GetAllEventsQuery, List<Events>>, GetAllEventsQueryHandler>();
            services.AddTransient<IQueryHandler<GetEventsByIdQuery, Events?>, GetEventsByIdQueryHandler>();
            services.AddTransient<ICommandHandler<CreateEventsCommand>, CreateEventsCommandHandler>();
            services.AddTransient<ICommandHandler<UpdateEventsCommand>, UpdateEventsCommandHandler>();
            services.AddTransient<ICommandHandler<DeleteEventsCommand>, DeleteEventsCommandHandler>();

            // Floors CQRS Handlers
            services.AddTransient<IQueryHandler<GetAllFloorsQuery, List<Floors>>, GetAllFloorsQueryHandler>();
            services.AddTransient<IQueryHandler<GetFloorsByIdQuery, Floors?>, GetFloorsByIdQueryHandler>();
            services.AddTransient<ICommandHandler<CreateFloorsCommand>, CreateFloorsCommandHandler>();
            services.AddTransient<ICommandHandler<UpdateFloorsCommand>, UpdateFloorsCommandHandler>();
            services.AddTransient<ICommandHandler<DeleteFloorsCommand>, DeleteFloorsCommandHandler>();

            //// NIMS CQRS Handlers
            //services.AddTransient<IQueryHandler<GetAllNimsQuery, List<Nims>>, GetAllNimsQueryHandler>();
            //services.AddTransient<IQueryHandler<GetNimsByIdQuery, Nims?>, GetNimsByIdQueryHandler>();
            //services.AddTransient<ICommandHandler<CreateNimsCommand>, CreateNimsCommandHandler>();
            //services.AddTransient<ICommandHandler<UpdateNimsCommand>, UpdateNimsCommandHandler>();
            //services.AddTransient<ICommandHandler<DeleteNimsCommand>, DeleteNimsCommandHandler>();

            // Nimscategorys CQRS Handlers
            services.AddTransient<IQueryHandler<GetAllNimscategorysQuery, List<Nimscategorys>>, GetAllNimscategorysQueryHandler>();
            services.AddTransient<IQueryHandler<GetNimscategorysByIdQuery, Nimscategorys?>, GetNimscategorysByIdQueryHandler>();
            services.AddTransient<ICommandHandler<CreateNimscategorysCommand>, CreateNimscategorysCommandHandler>();
            services.AddTransient<ICommandHandler<UpdateNimscategorysCommand>, UpdateNimscategorysCommandHandler>();
            services.AddTransient<ICommandHandler<DeleteNimscategorysCommand>, DeleteNimscategorysCommandHandler>();

            // Nimstypes CQRS Handlers
            services.AddTransient<IQueryHandler<GetAllNimstypesQuery, List<Nimstypes>>, GetAllNimstypesQueryHandler>();
            services.AddTransient<IQueryHandler<GetNimstypesByIdQuery, Nimstypes?>, GetNimstypesByIdQueryHandler>();
            services.AddTransient<ICommandHandler<CreateNimstypesCommand>, CreateNimstypesCommandHandler>();
            services.AddTransient<ICommandHandler<UpdateNimstypesCommand>, UpdateNimstypesCommandHandler>();
            services.AddTransient<ICommandHandler<DeleteNimstypesCommand>, DeleteNimstypesCommandHandler>();

            // Respondents CQRS Handlers
            services.AddTransient<IQueryHandler<GetAllRespondentsQuery, List<Respondents>>, GetAllRespondentsQueryHandler>();
            services.AddTransient<IQueryHandler<GetRespondentsByIdQuery, Respondents?>, GetRespondentsByIdQueryHandler>();
            services.AddTransient<ICommandHandler<CreateRespondentsCommand>, CreateRespondentsCommandHandler>();
            services.AddTransient<ICommandHandler<UpdateRespondentsCommand>, UpdateRespondentsCommandHandler>();
            services.AddTransient<ICommandHandler<DeleteRespondentsCommand>, DeleteRespondentsCommandHandler>();

            // Rooms CQRS Handlers
            services.AddTransient<IQueryHandler<GetAllRoomsQuery, List<Rooms>>, GetAllRoomsQueryHandler>();
            services.AddTransient<IQueryHandler<GetRoomsByIdQuery, Rooms?>, GetRoomsByIdQueryHandler>();
            services.AddTransient<ICommandHandler<CreateRoomsCommand>, CreateRoomsCommandHandler>();
            services.AddTransient<ICommandHandler<UpdateRoomsCommand>, UpdateRoomsCommandHandler>();
            services.AddTransient<ICommandHandler<DeleteRoomsCommand>, DeleteRoomsCommandHandler>();

            // StatusOptions CQRS Handlers
            services.AddTransient<IQueryHandler<GetAllStatusOptionsQuery, List<StatusOptions>>, GetAllStatusOptionsQueryHandler>();
            services.AddTransient<IQueryHandler<GetStatusOptionsByIdQuery, StatusOptions?>, GetStatusOptionsByIdQueryHandler>();
            services.AddTransient<ICommandHandler<CreateStatusOptionsCommand>, CreateStatusOptionsCommandHandler>();
            services.AddTransient<ICommandHandler<UpdateStatusOptionsCommand>, UpdateStatusOptionsCommandHandler>();
            services.AddTransient<ICommandHandler<DeleteStatusOptionsCommand>, DeleteStatusOptionsCommandHandler>();

            // Suites CQRS Handlers
            services.AddTransient<IQueryHandler<GetAllSuitesQuery, List<Suites>>, GetAllSuitesQueryHandler>();
            services.AddTransient<IQueryHandler<GetSuitesByIdQuery, Suites?>, GetSuitesByIdQueryHandler>();
            services.AddTransient<ICommandHandler<CreateSuitesCommand>, CreateSuitesCommandHandler>();
            services.AddTransient<ICommandHandler<UpdateSuitesCommand>, UpdateSuitesCommandHandler>();
            services.AddTransient<ICommandHandler<DeleteSuitesCommand>, DeleteSuitesCommandHandler>();


            // NIMS CQRS Handlers
            services.AddTransient<IQueryHandler<GetAllNimsQuery, List<Nims>>, GetAllNimsQueryHandler>();
            services.AddTransient<IQueryHandler<GetNimsByIdQuery, Nims?>, GetNimsByIdQueryHandler>();
            services.AddTransient<ICommandHandler<CreateNimsCommand>, CreateNimsCommandHandler>();
            services.AddTransient<ICommandHandler<UpdateNimsCommand>, UpdateNimsCommandHandler>();
            services.AddTransient<ICommandHandler<DeleteNimsCommand>, DeleteNimsCommandHandler>();

            // Note CQRS Handlers
            services.AddTransient<IQueryHandler<GetAllNoteQuery, List<Notes>>, GetAllNoteQueryHandler>();
            services.AddTransient<IQueryHandler<GetNoteByIdQuery, Notes?>, GetNoteByIdQueryHandler>();
            services.AddTransient<ICommandHandler<CreateNoteCommand>, CreateNoteCommandHandler>();
            services.AddTransient<ICommandHandler<UpdateNoteCommand>, UpdateNoteCommandHandler>();
            services.AddTransient<ICommandHandler<DeleteNoteCommand>, DeleteNoteCommandHandler>();

            //V2
            // Note CallerDetails Handlers
            services.AddTransient<IQueryHandler<GetAllCallerDetailsQuery, List<CallerDetails>>, GetAllCallerDetailsQueryHandler>();
            services.AddTransient<IQueryHandler<GetCallerDetailsByIdQuery, CallerDetails?>, GetCallerDetailsByIdQueryHandler>();
            services.AddTransient<ICommandHandler<CreateCallerDetailsCommand>, CreateCallerDetailsCommandHandler>();
            services.AddTransient<ICommandHandler<UpdateCallerDetailsCommand>, UpdateCallerDetailsCommandHandler>();
            services.AddTransient<ICommandHandler<DeleteCallerDetailsCommand>, DeleteCallerDetailsCommandHandler>();


            return services;
        }
    }
}
