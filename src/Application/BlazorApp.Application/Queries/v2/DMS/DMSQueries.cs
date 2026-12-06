#nullable enable
using BlazorApp.Application.Models.v2.DMS;
using BlazorApp.Domain.Models.v2;
using LiteBus;

namespace BlazorApp.Application.Queries.v2
{
    /// <summary>Query to retrieve a paginated, filtered, and sorted Incident Catalog.</summary>
    public record GetIncidentCatalogQuery(IncidentSearchFilter Filter) : IQuery<PagedResult<IncidentCatalogItemDto>>;

    /// <summary>Query to retrieve a single Incident Catalog item by identifier.</summary>
    public record GetIncidentCatalogByIdQuery(string IncidentId) : IQuery<IncidentCatalogItemDto?>;

    /// <summary>Query to retrieve a paginated and filtered Building Catalog.</summary>
    public record GetBuildingCatalogQuery(BuildingSearchFilter Filter) : IQuery<PagedResult<BuildingCatalogItemDto>>;

    /// <summary>Query to retrieve a paginated and filtered Resource Tracker Catalog.</summary>
    public record GetResourceCatalogQuery(ResourceSearchFilter Filter) : IQuery<PagedResult<ResourceCatalogItemDto>>;

    /// <summary>Query to retrieve all administrative status definitions.</summary>
    public record GetDmsStatusesQuery() : IQuery<List<RecordStatus>>;

    /// <summary>Query to retrieve all comments for a given incident or activity.</summary>
    public record GetDmsCommentsByTargetQuery(string TargetId) : IQuery<List<Comments>>;
}

