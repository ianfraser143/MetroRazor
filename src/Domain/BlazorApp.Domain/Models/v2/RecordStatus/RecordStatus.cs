using BlazorApp.Domain.Entities;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace BlazorApp.Domain.Models.v2;

[BsonIgnoreExtraElements]
public class RecordStatus : BaseEntity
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
    public RecordStatusTheme? Theme { get; set; }
}

[BsonIgnoreExtraElements]
public class RecordStatusTheme
{
    [BsonElement("light")]
    public RecordStatusThemeColor? Light { get; set; }

    [BsonElement("dark")]
    public RecordStatusThemeColor? Dark { get; set; }
}

[BsonIgnoreExtraElements]
public class RecordStatusThemeColor
{
    [BsonElement("background")]
    public string? Background { get; set; }
}