using BlazorApp.Domain.Entities;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System.Text.Json.Serialization;

namespace BlazorApp.Domain.Models.v2;

[BsonIgnoreExtraElements]
public class Buildings : BaseEntity
{




    [BsonElement("Address")]
    public string? Address { get; set; }

    [BsonElement("City")]
    public string? City { get; set; }

    [BsonElement("State")]
    public string? State { get; set; }

    [BsonElement("Street")]
    public string? Street { get; set; }

    [BsonElement("Zip")]
    public string? Zip { get; set; }

    [BsonElement("Height")]
    public string? Height { get; set; }

    [BsonElement("Owner")]
    public string? Owner { get; set; }

    [BsonElement("Phone")]
    public string? Phone { get; set; }

    [BsonElement("Description")]
    public string? Description { get; set; }

    [BsonElement("SquareFeet")]
    public string? SquareFeet { get; set; }

    [BsonIgnore]
    public List<BuildingTypes> BuildingTypes { get; set; } = [];

    [BsonElement("BuildingTypes")]
    [BsonRepresentation(BsonType.ObjectId)]
    [JsonIgnore]
    public List<string> BuildingTypeIds { get; set; } = [];

    public void UpdateBuildingTypeIds()
    {
        BuildingTypeIds = BuildingTypes
            .Select(buildingType => buildingType.Id)
            .Where(id => !string.IsNullOrWhiteSpace(id))
            .Select(id => id!)
            .ToList();
    }


}