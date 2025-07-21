using System;
using System.Collections.Generic;

namespace ModelAdmin.Domain.Entities;

public partial class GostergeCevapTurleri
{
    public int GostergeCevapTuruId { get; set; }

    public string? GostergeCevapTuru { get; set; }

    public DateTime OlusturmaZamani { get; set; }

    public string? OlusturanKisi { get; set; }

    public DateTime? GuncellemeZamani { get; set; }

    public string? GuncelleyenKisi { get; set; }

    public bool SilindiMi { get; set; }

    public DateTime? SilinmeTarihi { get; set; }

    public virtual ICollection<GostergeCevapSablonlari> GostergeCevapSablonlari { get; set; } = new List<GostergeCevapSablonlari>();

    public virtual ICollection<GostergeCevaplari> GostergeCevaplari { get; set; } = new List<GostergeCevaplari>();
}
