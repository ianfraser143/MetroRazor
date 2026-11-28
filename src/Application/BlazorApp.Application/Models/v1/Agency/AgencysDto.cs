using BlazorApp.Domain.Models.v1;

namespace BlazorApp.Application.Models.v1
{
    public class AgencysDto
    {
        public string? Id { get; set; }
        public bool IsActive { get; set; }
        public DateTime? CreateDate { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public Branchs? Branchs { get; set; }
        public string? FullName { get; set; }
        public string? Phone { get; set; }
        public string? PrimaryNumber { get; set; }
        public string? Website { get; set; }
        public string? EmailAddres { get; set; }

    }
}


