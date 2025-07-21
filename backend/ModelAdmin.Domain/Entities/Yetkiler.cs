using System;
using System.Collections.Generic;

namespace ModelAdmin.Domain.Entities;

public partial class Yetkiler
{
    public int YetkiId { get; set; }

    public string? YetkiKodu { get; set; }

    public string? YetkiAdi { get; set; }

    public string? Kategori { get; set; }

    public DateTime OlusturmaZamani { get; set; }

    public string? OlusturanKisi { get; set; }

    public DateTime? GuncellemeZamani { get; set; }

    public string? GuncelleyenKisi { get; set; }

    public bool SilindiMi { get; set; }

    public DateTime? SilinmeTarihi { get; set; }

    public virtual ICollection<RolYetki> RolYetki { get; set; } = new List<RolYetki>();
}
