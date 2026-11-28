using BlazorApp.Web.Data.Serializers;
using MongoDB.Bson.Serialization.Attributes;

namespace BlazorApp.Domain.Models.v2
{
    public class AppAccounts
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
        public string? username { get; set; }
        public string? email { get; set; }
        public string? firstName { get; set; }
        public string? lastName { get; set; }
        public string? role { get; set; }
        public bool? isActive { get; set; }
        public bool? isEmailVerified { get; set; }
        public bool? mfaEnabled { get; set; }

        [BsonId]
        [BsonSerializer(typeof(FlexibleObjectIdSerializer))]
        public Agencies agenciesId { get; set; }
        public string[] permissions { get; set; }
        public string? department { get; set; }


        [BsonSerializer(typeof(FlexibleDateTimeSerializer))]
        public DateTime? lastLoginAt { get; set; }


        [BsonSerializer(typeof(FlexibleDateTimeSerializer))]
        public DateTime? createdAt { get; set; }


        [BsonSerializer(typeof(FlexibleDateTimeSerializer))]
        public DateTime? updatedAt { get; set; }

    }

}