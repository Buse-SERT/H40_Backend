using System;
using System.Collections.Generic;

namespace ModelAdmin.Domain.Entities;

public partial class KullaniciRol
{
    public int KullaniciRolId { get; set; }

    public int? KullaniciId { get; set; }

    public int? RolId { get; set; }

    public DateTime OlusturmaZamani { get; set; }

    public string? OlusturanKisi { get; set; }

    public virtual Kullanicilar? Kullanici { get; set; }

    public virtual Roller? Rol { get; set; }
}
