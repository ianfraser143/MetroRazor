using BlazorApp.Web.Data.Serializers;
using MongoDB.Bson.Serialization.Attributes;

namespace BlazorApp.Domain.Models.v2
{
    public class Agencies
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
        public string? name { get; set; }
        public string? city { get; set; }
        public string? state { get; set; }
        public string[]? agencyReferenceIds { get; set; }
        public Agency[]? agencies { get; set; }


        [BsonSerializer(typeof(FlexibleDateTimeSerializer))]
        public DateTime? createdAt { get; set; }


        [BsonSerializer(typeof(FlexibleDateTimeSerializer))]
        public DateTime? updatedAt { get; set; }

    }


    public class Agency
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
        public string?   registryId { get; set; }
        public string? name { get; set; }
        public string? acronym { get; set; }
        public string? category { get; set; }
        public string[]? branchReferenceIds { get; set; }
        public Branch[]? branches { get; set; }
        public string[]? divisionReferenceIds { get; set; }
        public Division[]? divisions { get; set; }
        public string[]? unitReferenceIds { get; set; }
        public Unit[]? units { get; set; }
        public string[]? componentReferenceIds { get; set; }
        public Component[]? components { get; set; }
        public bool? routineStructureEmergencyResponder { get; set; }
        public string[]? directorateReferenceIds { get; set; }
        public Directorate[]? directorates { get; set; }
    }



    public class Branch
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
        public string? parentAgencyId { get; set; }
        public string?    name { get; set; }
    }



    public class Division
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
        public string? parentAgencyId { get; set; }
        public string?    name { get; set; }
    }



    public class Unit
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
        public string? parentAgencyId { get; set; }
        public string?    name { get; set; }
    }



    public class Component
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
        public string? parentAgencyId { get; set; }
        public string?    name { get; set; }
    }

 
    public class Directorate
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
        public string? parentAgencyId { get; set; }
        public string?    name { get; set; }
    }



}