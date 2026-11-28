using BlazorApp.Domain.Models.v1;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace BlazorApp.Application.Models.v1
{
    public class ActivityTracksDto
    {
        public string? Id { get; set; }
        public bool IsActive { get; set; }
        public DateTime? CreateDate { get; set; }
        public DateTime? ModifiedDate { get; set; }
        [BsonRepresentation(BsonType.ObjectId)]
        public string? ParentID { get; set; }
        public string? RefID { get; set; }
        public string? RefType { get; set; }
        public Suites? Suites { get; set; }

    }
}

