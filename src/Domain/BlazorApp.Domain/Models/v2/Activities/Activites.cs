using BlazorApp.Domain.Entities;
using BlazorApp.Web.Data.Serializers;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace BlazorApp.Domain.Models.v2
{
    public class Activites : BaseEntity
    {
        public string? dispatch_id { get; set; }

        // Stored as JSON string in Mongo
        [BsonRepresentation(BsonType.ObjectId)]
        public string? parentId { get; set; }

        // Stored as array of ObjectIds
        [BsonElement("nfirsIds")]
        [BsonRepresentation(BsonType.ObjectId)]
        public string[]? NFIRSIds { get; set; }

        // Stored as ObjectId
        [BsonRepresentation(BsonType.ObjectId)]
        public string? reportedBy { get; set; }

        public int? alarm_level { get; set; }

        public string? status { get; set; }

        // Stored as ObjectId
        [BsonRepresentation(BsonType.ObjectId)]
        public string? caller_details { get; set; }

        [BsonRepresentation(BsonType.ObjectId)]
        public string? floorId { get; set; }

        [BsonRepresentation(BsonType.ObjectId)]
        public string? roomId { get; set; }

        [BsonRepresentation(BsonType.ObjectId)]
        public string? areaStatusId { get; set; }

        public string[]? dispatched_units { get; set; }

        public string? statusFlag { get; set; }

        [BsonSerializer(typeof(FlexibleDateTimeSerializer))]
        public DateTime? detectedAt { get; set; }

        [BsonSerializer(typeof(FlexibleDateTimeSerializer))]
        public DateTime? resolvedAt { get; set; }
    }
}