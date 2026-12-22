using BlazorApp.Domain.Entities;
using BlazorApp.Web.Data.Serializers;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System.Text.Json.Serialization;

namespace BlazorApp.Domain.Models.v2
{
    public class AppAccounts : BaseEntity
    {

        public string? username { get; set; }
        public string? email { get; set; }
        public string? firstName { get; set; }
        public string? lastName { get; set; }
        public string? role { get; set; }

        [BsonElement("isActive")]
        [JsonIgnore]
        public bool? isActive { get; set; }

        public bool? isEmailVerified { get; set; }
        public bool? mfaEnabled { get; set; }

        [BsonElement("agenciesId")]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Agencies { get; set; }
        public string[] permissions { get; set; }
        public string? department { get; set; }


        [BsonSerializer(typeof(FlexibleDateTimeSerializer))]
        public DateTime? lastLoginAt { get; set; }

        [BsonElement("passwordChangedAt")]
        [BsonSerializer(typeof(FlexibleDateTimeSerializer))]
        public DateTime? passwordChangedAt { get; set; }

        [BsonElement("passwordHash")]
        [JsonIgnore]
        public string? passwordHash { get; set; }



    }

}