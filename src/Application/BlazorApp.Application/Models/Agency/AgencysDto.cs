using BlazorApp.Web.Data.Models;

namespace BlazorApp.Application.Models
{
    public class AgencysDto
    {
        public string? Id { get; set; }
        public bool IsActive { get; set; }
        public DateTime? CreateDate { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public Branchs? Branches { get; set; }
        public string? FullName { get; set; }
        public string? Phone { get; set; }
        public string? PrimaryNumber { get; set; }
        public string? Website { get; set; }
        public string? EmailAddres { get; set; }

    }
}


