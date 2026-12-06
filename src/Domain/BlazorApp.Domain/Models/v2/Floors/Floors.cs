using BlazorApp.Domain.Entities;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace BlazorApp.Domain.Models.v2;

[BsonIgnoreExtraElements]
public class Floors : BaseEntity
{


    [BsonElement("id")]
    public string? FloorId { get; set; }

    [BsonElement("name")]
    public string? Name { get; set; }



    [BsonRepresentation(BsonType.ObjectId)]
    [BsonElement("buildingId")]
    public string? BuildingId { get; set; }

    [BsonElement("floorNumber")]
    public int FloorNumber { get; set; }
}