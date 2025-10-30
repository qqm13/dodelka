using System;
using System.Collections.Generic;

namespace DEDLINEFRIDAY;

public partial class Product
{
    public int Id { get; set; }

    public string? Name { get; set; }

    public string? Description { get; set; }

    public decimal? Price { get; set; }

    public string? Stockquantity { get; set; }

    public string? Isactive { get; set; }

    public DateTime CreateAt { get; set; } = DateTime.UtcNow;

    public virtual ICollection<Item> Items { get; set; } = new List<Item>();
}
