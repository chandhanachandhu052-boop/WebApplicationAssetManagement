using System;
using System.Collections.Generic;

namespace WebApplicationAssetManagement.Models;

public partial class AssetDefinition
{
    public int AssetDefinitionId { get; set; }

    public int? AssetTypeId { get; set; }

    public string? AssetName { get; set; }

    public virtual AssetType? AssetType { get; set; }

    public virtual ICollection<PurchaseOrder> PurchaseOrders { get; set; } = new List<PurchaseOrder>();
}
