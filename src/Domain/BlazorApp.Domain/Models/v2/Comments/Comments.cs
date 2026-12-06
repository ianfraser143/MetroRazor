using BlazorApp.Domain.Entities;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace BlazorApp.Domain.Models.v2;



[BsonIgnoreExtraElements]
public class Comments : BaseEntity
{


    [BsonRepresentation(BsonType.ObjectId)]
    [BsonElement("resource_id")]
    public string? ResourceId { get; set; }

    [BsonRepresentation(BsonType.ObjectId)]
    [BsonElement("user_id")]
    public string? UserId { get; set; }

    [BsonElement("content")]
    public List<CommentContent>? Content { get; set; }





}

[BsonIgnoreExtraElements]
public class CommentContent
{
    [BsonElement("type")]
    public string? Type { get; set; }

    [BsonElement("content")]
    public List<CommentText>? Content { get; set; }
}

[BsonIgnoreExtraElements]
public class CommentText
{
    [BsonElement("type")]
    public string? Type { get; set; }

    [BsonElement("text")]
    public string? Text { get; set; }
}