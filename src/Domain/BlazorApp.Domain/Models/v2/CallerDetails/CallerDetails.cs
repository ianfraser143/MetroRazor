using BlazorApp.Web.Data.Serializers;
using MongoDB.Bson.Serialization.Attributes;

namespace BlazorApp.Domain.Models.v2
{
    public class CallerDetails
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
        public string? source { get; set; }

        public string? report { get; set; }
        public bool? isActive { get; set; }

        [BsonSerializer(typeof(FlexibleDateTimeSerializer))]
        public DateTime? createdAt { get; set; }


        [BsonSerializer(typeof(FlexibleDateTimeSerializer))]
        public DateTime? updatedAt { get; set; }

    }

}