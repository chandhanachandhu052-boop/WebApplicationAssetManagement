using System;
using System.Collections.Generic;

namespace WebApplicationAssetManagement.Models;

public partial class PurchaseOrder
{
    public int Poid { get; set; }

    public string? PoOrderNo { get; set; }

    public int? AssetDefinitionId { get; set; }

    public int? AssetTypeId { get; set; }

    public int? Quantity { get; set; }

    public int? VendorId { get; set; }

    public DateTime? PurchaseDate { get; set; }

    public string? Status { get; set; }

    public virtual AssetDefinition? AssetDefinition { get; set; }

    public virtual AssetType? AssetType { get; set; }

    public virtual Vendor? Vendor { get; set; }
}
