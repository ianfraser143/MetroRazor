using BlazorApp.Domain.Entities;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace BlazorApp.Domain.Models.v2;

[BsonIgnoreExtraElements]
public class AgenciesResources : BaseEntity
{


    [BsonElement("inventoryItems")]
    public List<InventoryItem>? InventoryItems { get; set; }

    [BsonElement("fieldResources")]
    public List<FieldResource>? FieldResources { get; set; }
}

[BsonIgnoreExtraElements]
public class InventoryItem : BaseEntity
{


    [BsonRepresentation(BsonType.ObjectId)]
    [BsonElement("parentId")]
    public string? ParentId { get; set; }

    [BsonElement("sku")]
    public string? Sku { get; set; }

    [BsonElement("name")]
    public string? Name { get; set; }

    [BsonElement("category")]
    public string? Category { get; set; }

    [BsonElement("location")]
    public InventoryLocation? Location { get; set; }

    [BsonElement("stock")]
    public InventoryStock? Stock { get; set; }

    [BsonElement("status")]
    public string? Status { get; set; }

    [BsonElement("lastAuditDate")]
    public string? LastAuditDate { get; set; }
}

[BsonIgnoreExtraElements]
public class InventoryLocation : BaseEntity
{


    [BsonRepresentation(BsonType.ObjectId)]
    [BsonElement("parentItemId")]
    public string? ParentItemId { get; set; }

    [BsonElement("warehouseId")]
    public string? WarehouseId { get; set; }

    [BsonElement("aisle")]
    public string? Aisle { get; set; }

    [BsonElement("bin")]
    public string? Bin { get; set; }

    [BsonElement("coordinates")]
    public Coordinates? Coordinates { get; set; }
}

[BsonIgnoreExtraElements]
public class Coordinates : BaseEntity
{


    [BsonRepresentation(BsonType.ObjectId)]
    [BsonElement("parentLocationId")]
    public string? ParentLocationId { get; set; }

    [BsonElement("lat")]
    public double Lat { get; set; }

    [BsonElement("lng")]
    public double Lng { get; set; }
}

[BsonIgnoreExtraElements]
public class InventoryStock : BaseEntity
{


    [BsonRepresentation(BsonType.ObjectId)]
    [BsonElement("parentItemId")]
    public string? ParentItemId { get; set; }

    [BsonElement("onHand")]
    public int OnHand { get; set; }

    [BsonElement("reserved")]
    public int Reserved { get; set; }

    [BsonElement("available")]
    public int Available { get; set; }

    [BsonElement("reorderThreshold")]
    public int ReorderThreshold { get; set; }

    [BsonElement("unit")]
    public string? Unit { get; set; }
}

[BsonIgnoreExtraElements]
public class FieldResource : BaseEntity
{


    [BsonRepresentation(BsonType.ObjectId)]
    [BsonElement("parentId")]
    public string? ParentId { get; set; }

    [BsonElement("resourceId")]
    public string? ResourceId { get; set; }

    [BsonElement("type")]
    public string? Type { get; set; }

    [BsonElement("status")]
    public string? Status { get; set; }

    [BsonElement("assignedWorkOrder")]
    public string? AssignedWorkOrder { get; set; }

    [BsonElement("vehicleId")]
    public string? VehicleId { get; set; }

    [BsonElement("equipmentOnboard")]
    public List<EquipmentOnboard>? EquipmentOnboard { get; set; }

    [BsonElement("stock")]
    public FieldResourceStock? Stock { get; set; }

    [BsonElement("currentLocation")]
    public ResourceLocation? CurrentLocation { get; set; }
}

[BsonIgnoreExtraElements]
public class EquipmentOnboard : BaseEntity
{


    [BsonRepresentation(BsonType.ObjectId)]
    [BsonElement("parentResourceId")]
    public string? ParentResourceId { get; set; }

    [BsonElement("sku")]
    public string? Sku { get; set; }

    [BsonElement("quantity")]
    public int Quantity { get; set; }
}

[BsonIgnoreExtraElements]
public class FieldResourceStock
{
    [BsonRepresentation(BsonType.ObjectId)]
    [BsonElement("_id")]
    public string? Id { get; set; }

    [BsonRepresentation(BsonType.ObjectId)]
    [BsonElement("parentResourceId")]
    public string? ParentResourceId { get; set; }

    [BsonElement("onHand")]
    public int OnHand { get; set; }

    [BsonElement("reserved")]
    public int Reserved { get; set; }

    [BsonElement("available")]
    public int Available { get; set; }

    [BsonElement("unit")]
    public string? Unit { get; set; }
}

[BsonIgnoreExtraElements]
public class ResourceLocation : BaseEntity
{


    [BsonRepresentation(BsonType.ObjectId)]
    [BsonElement("parentResourceId")]
    public string? ParentResourceId { get; set; }

    [BsonElement("lat")]
    public double Lat { get; set; }

    [BsonElement("lng")]
    public double Lng { get; set; }
}