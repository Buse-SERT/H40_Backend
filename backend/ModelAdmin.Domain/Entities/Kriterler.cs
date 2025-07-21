using System;
using System.Collections.Generic;

namespace ModelAdmin.Domain.Entities;

public partial class Kriterler
{
    public int KriterId { get; set; }

    public int? UstKriterId { get; set; }

    public string? KriterAdi { get; set; }

    public string? KriterAlias { get; set; }

    public string? KriterEtiketleri { get; set; }

    public string? DilAdi { get; set; }

    public short? Aktif { get; set; }

    public DateTime OlusturmaZamani { get; set; }

    public string? OlusturanKisi { get; set; }

    public DateTime? GuncellemeZamani { get; set; }

    public string? GuncelleyenKisi { get; set; }

    public bool SilindiMi { get; set; }

    public DateTime? SilinmeTarihi { get; set; }

    public virtual ICollection<Eslesmeler> Eslesmeler { get; set; } = new List<Eslesmeler>();

    public virtual ICollection<Kriterler> InverseUstKriter { get; set; } = new List<Kriterler>();

    public virtual Kriterler? UstKriter { get; set; }
}
