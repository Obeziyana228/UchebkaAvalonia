using System;
using System.Collections.Generic;

namespace UchebkaAvalonia.Data;

public partial class Order
{
    public int Id { get; set; }

    public decimal Total { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}
