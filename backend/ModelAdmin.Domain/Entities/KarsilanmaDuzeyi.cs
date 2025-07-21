using System;
using System.Collections.Generic;

namespace ModelAdmin.Domain.Entities;

public partial class KarsilanmaDuzeyi
{
    public int KarsilanmaDuzeyiId { get; set; }

    public int? UstKarsilanmaDuzeyiId { get; set; }

    public int? EslesmeId { get; set; }

    public int? SeviyeId { get; set; }

    public string? Turu { get; set; }

    public int? MaksimumPuan { get; set; }

    public int? MinimumPuan { get; set; }

    public string? KarsilanmaDuzeyi1 { get; set; }

    public string? DilAdi { get; set; }

    public DateTime OlusturmaZamani { get; set; }

    public string? OlusturanKisi { get; set; }

    public DateTime? GuncellemeZamani { get; set; }

    public string? GuncelleyenKisi { get; set; }

    public bool SilindiMi { get; set; }

    public DateTime? SilinmeTarihi { get; set; }

    public virtual Eslesmeler? Eslesme { get; set; }

    public virtual ICollection<KarsilanmaDuzeyi> InverseUstKarsilanmaDuzeyi { get; set; } = new List<KarsilanmaDuzeyi>();

    public virtual Seviyeler? Seviye { get; set; }

    public virtual KarsilanmaDuzeyi? UstKarsilanmaDuzeyi { get; set; }
}
