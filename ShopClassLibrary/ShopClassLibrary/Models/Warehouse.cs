using System;
using System.Collections.Generic;

namespace ShopClassLibrary.Models;

public partial class Warehouse
{
    public int WarehouseId { get; set; }

    public string Name { get; set; } = null!;

    public string? Address { get; set; }

    public virtual ICollection<Stock> Stocks { get; set; } = new List<Stock>();
}
