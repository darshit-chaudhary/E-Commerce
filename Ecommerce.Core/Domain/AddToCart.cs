using System;
using System.Collections.Generic;

namespace ECommerce.Core.Domain;

public partial class AddToCart
{
    public int Id { get; set; }

    public string ProductName { get; set; } = null!;

    public int Quantity { get; set; }

    public string? Image { get; set; }

    public string? Price { get; set; }

    public int? UserId { get; set; }

    public virtual User? User { get; set; }
}
