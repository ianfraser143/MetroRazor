using BlazorApp.Domain.Entities;
using MongoDB.Bson.Serialization.Attributes;

namespace BlazorApp.Domain.Models.v2
{
    public class NFIRS : BaseEntity
    {


        public string? system { get; set; }
        public string? field { get; set; }

        [BsonElement("series")]
        public NFIRSSeries[] series { get; set; } = [];



    }

    public class NFIRSSeries : BaseEntity
    {

        [BsonElement("seriesCode")]
        public string? seriesCode { get; set; }

        [BsonElement("seriesName")]
        public string? seriesName { get; set; }
        public string description { get; set; }
        public NFIRSType[] types { get; set; }
    }



    public class NFIRSType : BaseEntity
    {

        public string? code { get; set; }
        public string? type { get; set; }
        public NFIRSTypedetails typeDetails { get; set; }
        public string? codeRange { get; set; }
    }



    public class NFIRSTypedetails : BaseEntity
    {

        public string? category { get; set; }
        public string? description { get; set; }
        public string[] examples { get; set; }
    }



}