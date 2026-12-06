using BlazorApp.Domain.Models.v2;

namespace BlazorApp.Application.Models.v2
{
    public class AgenciesResourcesDto
    {
        public string? Id { get; set; }
        public List<InventoryItem>? InventoryItems { get; set; }
        public List<FieldResource>? FieldResources { get; set; }
    }
}