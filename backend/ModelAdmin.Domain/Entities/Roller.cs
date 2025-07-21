using System;
using System.Collections.Generic;

namespace ModelAdmin.Domain.Entities;

public partial class Roller
{
    public int RolId { get; set; }

    public string? RolKodu { get; set; }

    public string? RolAdi { get; set; }

    public string? Aciklama { get; set; }

    public bool? Aktif { get; set; }

    public DateTime OlusturmaZamani { get; set; }

    public string? OlusturanKisi { get; set; }

    public DateTime? GuncellemeZamani { get; set; }

    public string? GuncelleyenKisi { get; set; }

    public bool SilindiMi { get; set; }

    public DateTime? SilinmeTarihi { get; set; }

    public virtual ICollection<KullaniciRol> KullaniciRol { get; set; } = new List<KullaniciRol>();

    public virtual ICollection<RolYetki> RolYetki { get; set; } = new List<RolYetki>();
}
