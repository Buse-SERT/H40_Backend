using System;
using System.Collections.Generic;

namespace ModelAdmin.Domain.Entities;

public partial class Kullanicilar
{
    public int KullaniciId { get; set; }

    public int? UlkeId { get; set; }

    public int? KullaniciTuruId { get; set; }

    public string? KullaniciAdi { get; set; }

    public string? KullaniciSoyadi { get; set; }

    public string? Sifre { get; set; }

    public string? EPosta { get; set; }

    public bool? EPostaDogrulandi { get; set; }

    public string? MobilTelefon { get; set; }

    public string? IrtibatTercihi { get; set; }

    public string? Unvan { get; set; }

    public string? ArayuzDilAdi { get; set; }

    public string? DilAdi { get; set; }

    public DateTime OlusturmaZamani { get; set; }

    public string? OlusturanKisi { get; set; }

    public DateTime? GuncellemeZamani { get; set; }

    public string? GuncelleyenKisi { get; set; }

    public bool SilindiMi { get; set; }

    public DateTime? SilinmeTarihi { get; set; }

    public virtual ICollection<HastaneModelKullanicilar> HastaneModelKullanicilar { get; set; } = new List<HastaneModelKullanicilar>();

    public virtual ICollection<KullaniciRol> KullaniciRol { get; set; } = new List<KullaniciRol>();

    public virtual KullaniciTurleri? KullaniciTuru { get; set; }

    public virtual Ulkeler? Ulke { get; set; }
}
