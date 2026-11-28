using BlazorApp.Web.Data.Serializers;
using MongoDB.Bson.Serialization.Attributes;

namespace BlazorApp.Domain.Models.v2
{
    public class Dispatch
    {
        public string dispatch_id { get; set; }
        public DateTime timestamp { get; set; }
        public string incident_type { get; set; }
        public string priority { get; set; }
        public int alarm_level { get; set; }
        public Location location { get; set; }
        public Caller_Details caller_details { get; set; }
        public string[] dispatched_units { get; set; }

    }

    public class Location
    {
        public string building_name { get; set; }
        public string address { get; set; }
        public string city { get; set; }
        public string state { get; set; }
        public string zip { get; set; }
        public string cross_streets { get; set; }
        public string floor { get; set; }
        public string suite { get; set; }
    }

    public class Caller_Details
    {
        public string source { get; set; }
        public string report { get; set; }
    }

}