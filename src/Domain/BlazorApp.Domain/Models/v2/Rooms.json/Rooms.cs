using BlazorApp.Domain.Entities;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace BlazorApp.Domain.Models.v2;

[BsonIgnoreExtraElements]
public class Rooms : BaseEntity
{




    [BsonElement("name")]
    public string? Name { get; set; }

    [BsonElement("description")]
    public string? Description { get; set; }

    [BsonRepresentation(BsonType.ObjectId)]
    [BsonElement("buildingId")]
    public string? BuildingId { get; set; }

    [BsonRepresentation(BsonType.ObjectId)]
    [BsonElement("floorId")]
    public string? FloorId { get; set; }
}