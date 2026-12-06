using BlazorApp.Domain.Models.v2;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace BlazorApp.Application.Models.v2
{
    public class DispatchDto
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        [BsonElement("_id")]
        public string? Id { get; set; }

        public string? dispatch_id { get; set; }
        public DateTime? timestamp { get; set; }
        public string? incident_type { get; set; }
        public string? priority { get; set; }
        public int? alarm_level { get; set; }
        public string? location_building_name { get; set; }
        public string? location_address { get; set; }
        public string? location_city { get; set; }
        public string? location_state { get; set; }
        public string? location_zip { get; set; }
        public string? caller_source { get; set; }
        public string? caller_report { get; set; }
        public Location location { get; set; }
        public Caller_Details caller_details { get; set; }
    }
}