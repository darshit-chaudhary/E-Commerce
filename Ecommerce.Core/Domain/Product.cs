using System;
using System.Collections.Generic;

namespace ECommerce.Core.Domain;

public partial class Product
{
    public int Id { get; set; }

    public string? Name { get; set; }

    public string? About { get; set; }

    public string? Price { get; set; }

    public int? CategoryId { get; set; }

    public string? Image { get; set; }

    public virtual Category? Category { get; set; }
}
