using BlazorApp.Domain.Models.v2;

namespace BlazorApp.Application.Models.v2
{
    public class ActivitesDto
    {
        public string? Id { get; set; }
        public string? dispatch_id { get; set; }
        public string? parentId_Id { get; set; }
        public int? alarm_level { get; set; }
        public string? status { get; set; }
        public string? caller_details_Id { get; set; }
        public string? caller_details_source { get; set; }
        public string? caller_details_report { get; set; }
        public string? statusFlag { get; set; }
        public DateTime? detectedAt { get; set; }
        public DateTime? resolvedAt { get; set; }
        public DateTime? createdAt { get; set; }
        public DateTime? updatedAt { get; set; }

        public AppAccounts? reportedBy { get; set; }
        public string? parentId { get; set; }
        public CallerDetails? caller_details { get; set; }
        public NFIRS[] NFIRS { get; set; }
    }
}