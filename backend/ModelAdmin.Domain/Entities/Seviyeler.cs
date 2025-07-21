using System;
using System.Collections.Generic;

namespace ModelAdmin.Domain.Entities;

public partial class Seviyeler
{
    public int SeviyeId { get; set; }

    public int? UstSeviyeId { get; set; }

    public string? SeviyeAdi { get; set; }

    public string? DilAdi { get; set; }

    public DateTime OlusturmaZamani { get; set; }

    public string? OlusturanKisi { get; set; }

    public DateTime? GuncellemeZamani { get; set; }

    public string? GuncelleyenKisi { get; set; }

    public bool SilindiMi { get; set; }

    public DateTime? SilinmeTarihi { get; set; }

    public virtual ICollection<Eslesmeler> Eslesmeler { get; set; } = new List<Eslesmeler>();

    public virtual ICollection<Seviyeler> InverseUstSeviye { get; set; } = new List<Seviyeler>();

    public virtual ICollection<KarsilanmaDuzeyi> KarsilanmaDuzeyi { get; set; } = new List<KarsilanmaDuzeyi>();

    public virtual ICollection<ModelSeviye> ModelSeviye { get; set; } = new List<ModelSeviye>();

    public virtual Seviyeler? UstSeviye { get; set; }
}
