using System;
using System.Collections.Generic;

namespace ECommerce.Core.Domain;

public partial class User
{
    public int Id { get; set; }

    public string? Name { get; set; }

    public string? EmailId { get; set; }

    public string? MobNo { get; set; }

    public string? Password { get; set; }

    public string? Address { get; set; }

    public virtual ICollection<Cart> Carts { get; set; } = new List<Cart>();
}
