using System;
using System.Collections.Generic;

namespace ModelAdmin.Domain.Entities;

public partial class HastaneTurleri
{
    public int HastaneTuruId { get; set; }

    public int? UstHastaneTuruId { get; set; }

    public string? HastaneTuruAdi { get; set; }

    public string? DilAdi { get; set; }

    public DateTime OlusturmaZamani { get; set; }

    public string? OlusturanKisi { get; set; }

    public DateTime? GuncellemeZamani { get; set; }

    public string? GuncelleyenKisi { get; set; }

    public bool SilindiMi { get; set; }

    public DateTime? SilinmeTarihi { get; set; }

    public virtual ICollection<Hastaneler> Hastaneler { get; set; } = new List<Hastaneler>();

    public virtual ICollection<HastaneTurleri> InverseUstHastaneTuru { get; set; } = new List<HastaneTurleri>();

    public virtual ICollection<ModelHastaneTuru> ModelHastaneTuru { get; set; } = new List<ModelHastaneTuru>();

    public virtual HastaneTurleri? UstHastaneTuru { get; set; }
}
