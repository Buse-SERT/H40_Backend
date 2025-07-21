using System;
using System.Collections.Generic;

namespace ModelAdmin.Domain.Entities;

public partial class HastaneModelKullanicilar
{
    public int HastaneModelKullaniciId { get; set; }

    public int? HastaneModelId { get; set; }

    public int? KullaniciId { get; set; }

    public int? KullaniciTuruId { get; set; }

    public bool? KayitliKullanici { get; set; }

    public string? DelegeKullaniciAdi { get; set; }

    public string? DelegeKullaniciEposta { get; set; }

    public string? AnketUrl { get; set; }

    public DateTime? DelagasyonTarihi { get; set; }

    public DateTime OlusturmaZamani { get; set; }

    public string? OlusturanKisi { get; set; }

    public DateTime? GuncellemeZamani { get; set; }

    public string? GuncelleyenKisi { get; set; }

    public bool SilindiMi { get; set; }

    public DateTime? SilinmeTarihi { get; set; }

    public virtual HastaneModel? HastaneModel { get; set; }

    public virtual Kullanicilar? Kullanici { get; set; }

    public virtual KullaniciTurleri? KullaniciTuru { get; set; }
}
