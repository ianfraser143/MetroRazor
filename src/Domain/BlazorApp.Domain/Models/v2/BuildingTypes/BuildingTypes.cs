using BlazorApp.Domain.Entities;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace BlazorApp.Domain.Models.v2;

[BsonIgnoreExtraElements]
public class BuildingTypes : BaseEntity
{


    [BsonElement("name")]
    public string? Name { get; set; }



}