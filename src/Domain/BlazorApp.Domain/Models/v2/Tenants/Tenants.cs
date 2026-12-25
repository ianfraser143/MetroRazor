using BlazorApp.Domain.Entities;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace BlazorApp.Domain.Models.v2;

public sealed class Tenants : BaseEntity
{
    [BsonElement("buildingId")]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? BuildingId { get; set; }

    [BsonElement("floorId")]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? FloorId { get; set; }

    [BsonElement("roomId")]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? RoomId { get; set; }

    [BsonElement("name")]
    public string? Name { get; set; }

    [BsonElement("floorNumber")]
    public int? FloorNumber { get; set; }

    [BsonElement("suiteNumber")]
    public string? SuiteNumber { get; set; }

    [BsonElement("employees")]
    public int? Employees { get; set; }

    [BsonElement("phone")]
    public string? Phone { get; set; }

    [BsonElement("contact")]
    public string? Contact { get; set; }
}
