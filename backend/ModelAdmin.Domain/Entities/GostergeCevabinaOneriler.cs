using System;
using System.Collections.Generic;

namespace ModelAdmin.Domain.Entities;

public partial class GostergeCevabinaOneriler
{
    public int GostergeCevabinaOnerilerId { get; set; }

    public int? UstGostergeCevabinaOnerilerId { get; set; }

    public int? GostergeCevapId { get; set; }

    public int? KullaniciTuruId { get; set; }

    public string? GostergeCevabinaOneri { get; set; }

    public string? DilAdi { get; set; }

    public DateTime OlusturmaZamani { get; set; }

    public string? OlusturanKisi { get; set; }

    public DateTime? GuncellemeZamani { get; set; }

    public string? GuncelleyenKisi { get; set; }

    public bool SilindiMi { get; set; }

    public DateTime? SilinmeTarihi { get; set; }

    public virtual ICollection<Eslesmeler> Eslesmeler { get; set; } = new List<Eslesmeler>();

    public virtual GostergeCevaplari? GostergeCevap { get; set; }

    public virtual ICollection<GostergeCevabinaOneriler> InverseUstGostergeCevabinaOneriler { get; set; } = new List<GostergeCevabinaOneriler>();

    public virtual KullaniciTurleri? KullaniciTuru { get; set; }

    public virtual GostergeCevabinaOneriler? UstGostergeCevabinaOneriler { get; set; }
}
