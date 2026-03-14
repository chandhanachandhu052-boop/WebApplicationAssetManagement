using System;
using System.Collections.Generic;

namespace WebApplicationAssetManagement.Models;

public partial class AssetType
{
    public int AssetTypeId { get; set; }

    public string? AssetTypeName { get; set; }

    public virtual ICollection<AssetDefinition> AssetDefinitions { get; set; } = new List<AssetDefinition>();

    public virtual ICollection<PurchaseOrder> PurchaseOrders { get; set; } = new List<PurchaseOrder>();

    public virtual ICollection<Vendor> Vendors { get; set; } = new List<Vendor>();
}
