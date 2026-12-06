using BlazorApp.Domain.Entities;
using BlazorApp.Web.Data.Serializers;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace BlazorApp.Domain.Models.v2;

[BsonIgnoreExtraElements]
public class Incidents : BaseEntity
{
    [BsonElement("status")]
    public string? Status { get; set; }

    [BsonElement("statusFlag")]
    public string? StatusFlag { get; set; }

    [BsonSerializer(typeof(FlexibleDateTimeSerializer))]
    [BsonElement("detectedAt")]
    public DateTime? DetectedAt { get; set; }

    [BsonSerializer(typeof(FlexibleDateTimeSerializer))]
    [BsonElement("resolvedAt")]
    public DateTime? ResolvedAt { get; set; }

    [BsonRepresentation(BsonType.ObjectId)]
    [BsonElement("reportedBy")]
    public string? ReportedBy { get; set; }

    [BsonRepresentation(BsonType.ObjectId)]
    [BsonElement("buildingIds")]
    public List<string>? BuildingIds { get; set; }
}