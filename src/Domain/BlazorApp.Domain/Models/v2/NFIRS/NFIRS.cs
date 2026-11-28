using BlazorApp.Web.Data.Serializers;
using MongoDB.Bson.Serialization.Attributes;

namespace BlazorApp.Domain.Models.v2
{
    public class NFIRS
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

        public string? system { get; set; }
        public string? field { get; set; }

        public NFIRSSeries[] series { get; set; }

        [BsonSerializer(typeof(FlexibleDateTimeSerializer))]
        public DateTime? createdAt { get; set; }


        [BsonSerializer(typeof(FlexibleDateTimeSerializer))]
        public DateTime? updatedAt { get; set; }

    }

    public class NFIRSSeries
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
        public string? seriesCode { get; set; }
        public string? seriesName { get; set; }
        public string description { get; set; }
        public NFIRSType[] types { get; set; }
    }



    public class NFIRSType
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
        public string? code { get; set; }
        public string? type { get; set; }
        public NFIRSTypedetails typeDetails { get; set; }
        public string? codeRange { get; set; }
    }

 

    public class NFIRSTypedetails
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
        public string? category { get; set; }
        public string? description { get; set; }
        public string[] examples { get; set; }
    }



}