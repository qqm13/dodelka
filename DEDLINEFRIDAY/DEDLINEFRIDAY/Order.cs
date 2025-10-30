using System;
using System.Collections.Generic;

namespace DEDLINEFRIDAY;

public partial class Order
{
    public int Id { get; set; }

    public int Userid { get; set; }

    public string? House { get; set; }

    public string? Street { get; set; }

    public string? City { get; set; }

    public int? PostalCode { get; set; }

    public string? PaymentMethod { get; set; }

    public virtual ICollection<Item> Items { get; set; } = new List<Item>();

    public virtual User User { get; set; } = null!;
}
