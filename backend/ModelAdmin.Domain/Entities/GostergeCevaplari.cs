using System;
using System.Collections.Generic;

namespace ModelAdmin.Domain.Entities;

public partial class GostergeCevaplari
{
    public int GostergeCevapId { get; set; }

    public int? UstGostergeCevapId { get; set; }

    public int? GostergeId { get; set; }

    public int? GostergeCevapTuruId { get; set; }

    public int? KullaniciTuruId { get; set; }

    public string? GostergeCevapOnemi { get; set; }

    public string? GostergeCevapAdi { get; set; }

    public int? GostergeCevapPuani { get; set; }

    public short? GosterimSirasi { get; set; }

    public string? DilAdi { get; set; }

    public short? Aktif { get; set; }

    public DateTime OlusturmaZamani { get; set; }

    public string? OlusturanKisi { get; set; }

    public DateTime? GuncellemeZamani { get; set; }

    public string? GuncelleyenKisi { get; set; }

    public bool SilindiMi { get; set; }

    public DateTime? SilinmeTarihi { get; set; }

    public virtual ICollection<Eslesmeler> Eslesmeler { get; set; } = new List<Eslesmeler>();

    public virtual Gostergeler? Gosterge { get; set; }

    public virtual ICollection<GostergeCevabinaOneriler> GostergeCevabinaOneriler { get; set; } = new List<GostergeCevabinaOneriler>();

    public virtual GostergeCevapTurleri? GostergeCevapTuru { get; set; }

    public virtual ICollection<GostergeCevaplari> InverseUstGostergeCevap { get; set; } = new List<GostergeCevaplari>();

    public virtual KullaniciTurleri? KullaniciTuru { get; set; }

    public virtual GostergeCevaplari? UstGostergeCevap { get; set; }
}
