using BlazorApp.Domain.Entities;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace BlazorApp.Domain.Models.v2;

[BsonIgnoreExtraElements]
public class StatusTracker : BaseEntity
{


    [BsonRepresentation(BsonType.ObjectId)]
    [BsonElement("resourceId")]
    public string? ResourceId { get; set; }

    [BsonElement("areastatusId")]
    public List<string>? AreaStatusIds { get; set; }

    [BsonElement("recordstatusId")]
    public List<string>? RecordStatusIds { get; set; }


}