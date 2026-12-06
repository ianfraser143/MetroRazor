using BlazorApp.Domain.Entities;

namespace BlazorApp.Domain.Models.v2
{
    public class Agencies : BaseEntity
    {

        public string? name { get; set; }
        public string? city { get; set; }
        public string? state { get; set; }
        public string[]? agencyReferenceIds { get; set; }
        public Agency[]? agencies { get; set; }


    }

    public class Agency : BaseEntity
    {

        public string? registryId { get; set; }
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

    public class Branch : BaseEntity
    {

        public string? parentAgencyId { get; set; }
        public string? name { get; set; }
    }

    public class Division : BaseEntity
    {

        public string? parentAgencyId { get; set; }
        public string? name { get; set; }
    }

    public class Unit : BaseEntity
    {

        public string? parentAgencyId { get; set; }
        public string? name { get; set; }
    }

    public class Component : BaseEntity
    {

        public string? parentAgencyId { get; set; }
        public string? name { get; set; }
    }

    public class Directorate : BaseEntity
    {

        public string? parentAgencyId { get; set; }
        public string? name { get; set; }
    }



}