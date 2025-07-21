using System;
using System.Collections.Generic;

namespace ModelAdmin.Domain.Entities;

public partial class GostergeCevapSablonlari
{
    public int GostergeCevapSablonuId { get; set; }

    public int? UstGostergeCevapSablonuId { get; set; }

    public int? GostergeCevapTuruId { get; set; }

    public string? GostergeCevapSablonAdi { get; set; }

    public string? GostergeCevapAdi { get; set; }

    public int? GostergeCevapPuani { get; set; }

    public string? DilAdi { get; set; }

    public DateTime OlusturmaZamani { get; set; }

    public string? OlusturanKisi { get; set; }

    public DateTime? GuncellemeZamani { get; set; }

    public string? GuncelleyenKisi { get; set; }

    public bool SilindiMi { get; set; }

    public DateTime? SilinmeTarihi { get; set; }

    public virtual GostergeCevapTurleri? GostergeCevapTuru { get; set; }

    public virtual ICollection<GostergeCevapSablonlari> InverseUstGostergeCevapSablonu { get; set; } = new List<GostergeCevapSablonlari>();

    public virtual GostergeCevapSablonlari? UstGostergeCevapSablonu { get; set; }
}
