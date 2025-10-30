using System;
using System.Collections.Generic;

namespace DEDLINEFRIDAY;

public partial class Item
{
    public int Id { get; set; }

    public int Productid { get; set; }

    public int Orderid { get; set; }

    public int? Count { get; set; }

    public virtual Order Order { get; set; } = null!;

    public virtual Product Product { get; set; } = null!;
}
