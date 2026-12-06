using BlazorApp.Domain.Models.v2;

namespace BlazorApp.Application.Models.v2
{
    public class RecordStatusDto
    {

        public string? Id { get; set; }

        public string? Label { get; set; }

        public string? Description { get; set; }

        public string? Category { get; set; }

        public int SortOrder { get; set; }

        public bool IsTerminal { get; set; }

        public RecordStatusTheme? Theme { get; set; }
    }
}