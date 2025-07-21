using System;
using System.Collections.Generic;

namespace ModelAdmin.Domain.Entities;

public partial class Gostergeler
{
    public int GostergeId { get; set; }

    public int? UstGostergeId { get; set; }

    public string? GostergeAdi { get; set; }

    public string? GostergeAllias { get; set; }

    public string? GostergeEtiketleri { get; set; }

    public string? GostergeAciklamasi { get; set; }

    public string? GostergeOrnekUygulama { get; set; }

    public string? DilAdi { get; set; }

    public short? Aktif { get; set; }

    public DateTime OlusturmaZamani { get; set; }

    public string? OlusturanKisi { get; set; }

    public DateTime? GuncellemeZamani { get; set; }

    public string? GuncelleyenKisi { get; set; }

    public bool SilindiMi { get; set; }

    public DateTime? SilinmeTarihi { get; set; }

    public virtual ICollection<Eslesmeler> Eslesmeler { get; set; } = new List<Eslesmeler>();

    public virtual ICollection<GostergeCevaplari> GostergeCevaplari { get; set; } = new List<GostergeCevaplari>();

    public virtual ICollection<Gostergeler> InverseUstGosterge { get; set; } = new List<Gostergeler>();

    public virtual Gostergeler? UstGosterge { get; set; }
}
