using BlazorApp.Web.Data.Serializers;
using MongoDB.Bson.Serialization.Attributes;

namespace BlazorApp.Domain.Models.v2
{
    public class CallerDeActivitestails
    {
        [BsonId]
        [BsonSerializer(typeof(FlexibleObjectIdSerializer))]
        public string? _id { get; set; }

        [BsonIgnore]
        public string? Id
        {
            get => _id;
            set => _id = value;
        }

        public string? dispatch_id { get; set; }
        [BsonId]
        [BsonSerializer(typeof(FlexibleObjectIdSerializer))]
        public Parentid? parentId { get; set; }
        [BsonId]
        [BsonSerializer(typeof(FlexibleObjectIdSerializer))]
        public NFIRS[] nfirs { get; set; }
        [BsonId]
        [BsonSerializer(typeof(FlexibleObjectIdSerializer))]
        public AppAccounts? reportedBy { get; set; }
        public int? alarm_level { get; set; }
        public string? status { get; set; }
        [BsonId]
        [BsonSerializer(typeof(FlexibleObjectIdSerializer))]
        public CallerDetails? caller_details { get; set; }
        public string[] dispatched_units { get; set; }
        public string? statusFlag { get; set; }
        [BsonSerializer(typeof(FlexibleDateTimeSerializer))]

        public DateTime? detectedAt { get; set; }
        [BsonSerializer(typeof(FlexibleDateTimeSerializer))]

        public DateTime? resolvedAt { get; set; }


        [BsonSerializer(typeof(FlexibleDateTimeSerializer))]
        public DateTime? createdAt { get; set; }


        [BsonSerializer(typeof(FlexibleDateTimeSerializer))]
        public DateTime? updatedAt { get; set; }

    }


    public class Parentid
    {
        [BsonId]
        [BsonSerializer(typeof(FlexibleObjectIdSerializer))]
        public string? _id { get; set; }

        [BsonIgnore]
        public string? Id
        {
            get => _id;
            set => _id = value;
        }
    }








}