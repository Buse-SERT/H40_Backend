using System;
using System.Collections.Generic;

namespace ModelAdmin.Domain.Entities;

public partial class HastaneModel
{
    public int HastaneModelId { get; set; }

    public int? HastaneId { get; set; }

    public int? ModelId { get; set; }

    public string? DilAdi { get; set; }

    public DateTime? AtanmaTarihi { get; set; }

    public DateTime? SonGecerlilikTarihi { get; set; }

    public bool? Aktif { get; set; }

    public DateTime OlusturmaZamani { get; set; }

    public string? OlusturanKisi { get; set; }

    public DateTime? GuncellemeZamani { get; set; }

    public string? GuncelleyenKisi { get; set; }

    public bool SilindiMi { get; set; }

    public DateTime? SilinmeTarihi { get; set; }

    public virtual Hastaneler? Hastane { get; set; }

    public virtual ICollection<HastaneModelKullanicilar> HastaneModelKullanicilar { get; set; } = new List<HastaneModelKullanicilar>();

    public virtual Modeller? Model { get; set; }
}
