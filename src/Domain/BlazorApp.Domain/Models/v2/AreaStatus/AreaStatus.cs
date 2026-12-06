using BlazorApp.Domain.Entities;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace BlazorApp.Domain.Models.v2;

[BsonIgnoreExtraElements]
public class AreaStatus : BaseEntity
{



    [BsonElement("label")]
    public string? Label { get; set; }

    [BsonElement("description")]
    public string? Description { get; set; }

    [BsonElement("category")]
    public string? Category { get; set; }

    [BsonElement("sortOrder")]
    public int SortOrder { get; set; }

    [BsonElement("isTerminal")]
    public bool IsTerminal { get; set; }

    [BsonElement("theme")]
    public Theme? Theme { get; set; }

}

[BsonIgnoreExtraElements]
public class Theme
{
    [BsonElement("light")]
    public ThemeColor? Light { get; set; }

    [BsonElement("dark")]
    public ThemeColor? Dark { get; set; }
}

[BsonIgnoreExtraElements]
public class ThemeColor
{
    [BsonElement("background")]
    public string? Background { get; set; }
}