using BlazorApp.Domain.Entities;

namespace BlazorApp.Domain.Models.v2
{
    public class NFIRS : BaseEntity
    {


        public string? system { get; set; }
        public string? field { get; set; }

        public NFIRSSeries[] series { get; set; }



    }

    public class NFIRSSeries : BaseEntity
    {

        public string? seriesCode { get; set; }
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