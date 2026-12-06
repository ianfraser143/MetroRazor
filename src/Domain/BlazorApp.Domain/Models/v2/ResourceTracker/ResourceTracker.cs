using BlazorApp.Domain.Entities;
using BlazorApp.Web.Data.Serializers;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace BlazorApp.Domain.Models.v2
{
    [BsonIgnoreExtraElements]
    public class ResourceTracker : BaseEntity
    {
        [BsonRepresentation(BsonType.ObjectId)]
        [BsonElement("allocationId")]
        public string? AllocationId { get; set; }

        [BsonElement("sku")]
        public string? Sku { get; set; }

        [BsonElement("productName")]
        public string? ProductName { get; set; }

        [BsonElement("status")]
        public string? Status { get; set; }

        [BsonElement("priority")]
        public string? Priority { get; set; }

        [BsonElement("sourceFacility")]
        public ResourceTrackerReference? SourceFacility { get; set; }

        [BsonElement("destinationStore")]
        public ResourceTrackerReference? DestinationStore { get; set; }

        [BsonElement("quantities")]
        public ResourceTrackerQuantities? Quantities { get; set; }

        [BsonElement("timestamps")]
        public ResourceTrackerTimestamps? Timestamps { get; set; }
    }

    [BsonIgnoreExtraElements]
    public class ResourceTrackerReference : BaseEntity
    {
        [BsonRepresentation(BsonType.ObjectId)]
        [BsonElement("parentId")]
        public string? ParentId { get; set; }
    }

    [BsonIgnoreExtraElements]
    public class ResourceTrackerQuantities : BaseEntity
    {
        [BsonRepresentation(BsonType.ObjectId)]
        [BsonElement("parentId")]
        public string? ParentId { get; set; }

        [BsonElement("requested")]
        public int? Requested { get; set; }

        [BsonElement("allocated")]
        public int? Allocated { get; set; }

        [BsonElement("picked")]
        public int? Picked { get; set; }

        [BsonElement("inTransit")]
        public int? InTransit { get; set; }

        [BsonElement("received")]
        public int? Received { get; set; }

        [BsonElement("backordered")]
        public int? Backordered { get; set; }
    }

    [BsonIgnoreExtraElements]
    public class ResourceTrackerTimestamps //: BaseEntity
    {
        [BsonRepresentation(BsonType.ObjectId)]
        [BsonElement("parentId")]
        public string? ParentId { get; set; }

        [BsonSerializer(typeof(FlexibleDateTimeSerializer))]
        [BsonElement("createdAt")]
        public DateTime? CreatedAt { get; set; }

        [BsonSerializer(typeof(FlexibleDateTimeSerializer))]
        [BsonElement("allocatedAt")]
        public DateTime? AllocatedAt { get; set; }

        [BsonSerializer(typeof(FlexibleDateTimeSerializer))]
        [BsonElement("returnedAt")]
        public DateTime? ReturnedAt { get; set; }

        [BsonSerializer(typeof(FlexibleDateTimeSerializer))]
        [BsonElement("lastUpdated")]
        public DateTime? LastUpdated { get; set; }
    }
}