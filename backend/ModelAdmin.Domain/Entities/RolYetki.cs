using System;
using System.Collections.Generic;

namespace ModelAdmin.Domain.Entities;

public partial class RolYetki
{
    public int RolYetkiId { get; set; }

    public int? RolId { get; set; }

    public int? YetkiId { get; set; }

    public DateTime OlusturmaZamani { get; set; }

    public string? OlusturanKisi { get; set; }

    public virtual Roller? Rol { get; set; }

    public virtual Yetkiler? Yetki { get; set; }
}
