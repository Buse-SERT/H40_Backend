using System;
using System.Collections.Generic;

namespace ModelAdmin.Domain.Entities;

public partial class KullaniciTurleri
{
    public int KullaniciTuruId { get; set; }

    public int? UstKullaniciTuruId { get; set; }

    public string? KullaniciTuruAdi { get; set; }

    public string? Aciklama { get; set; }

    public string? DilAdi { get; set; }

    public DateTime OlusturmaZamani { get; set; }

    public string? OlusturanKisi { get; set; }

    public DateTime? GuncellemeZamani { get; set; }

    public string? GuncelleyenKisi { get; set; }

    public bool SilindiMi { get; set; }

    public DateTime? SilinmeTarihi { get; set; }

    public virtual ICollection<Eslesmeler> Eslesmeler { get; set; } = new List<Eslesmeler>();

    public virtual ICollection<GostergeCevabinaOneriler> GostergeCevabinaOneriler { get; set; } = new List<GostergeCevabinaOneriler>();

    public virtual ICollection<GostergeCevaplari> GostergeCevaplari { get; set; } = new List<GostergeCevaplari>();

    public virtual ICollection<HastaneModelKullanicilar> HastaneModelKullanicilar { get; set; } = new List<HastaneModelKullanicilar>();

    public virtual ICollection<KullaniciTurleri> InverseUstKullaniciTuru { get; set; } = new List<KullaniciTurleri>();

    public virtual ICollection<Kullanicilar> Kullanicilar { get; set; } = new List<Kullanicilar>();

    public virtual ICollection<ModelKullaniciKapsami> ModelKullaniciKapsami { get; set; } = new List<ModelKullaniciKapsami>();

    public virtual KullaniciTurleri? UstKullaniciTuru { get; set; }
}
