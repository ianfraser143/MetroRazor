using BlazorApp.Web.Data.Serializers;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace BlazorApp.Domain.Entities;

/// <summary>
/// Base entity class for all domain entities
/// </summary>
public abstract class BaseEntity
{


    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    [BsonElement("IsActive")]
    public bool? IsActive { get; set; }

    [BsonElement("createdAt")]
    [BsonSerializer(typeof(FlexibleDateTimeSerializer))]
    public DateTime? CreatedAt { get; set; }

    [BsonElement("updatedAt")]
    [BsonSerializer(typeof(FlexibleDateTimeSerializer))]
    public DateTime? UpdatedAt { get; set; }
}
