using System;
using System.Collections.Generic;

namespace ModelAdmin.Domain.Entities;

public partial class Sehirler
{
    public int SehirId { get; set; }

    public int UlkeId { get; set; }

    public string SehirAdi { get; set; } = null!;

    public string? BolgeAdi { get; set; }

    public string? NutsAdi { get; set; }

    public DateTime OlusturmaZamani { get; set; }

    public string? OlusturanKisi { get; set; }

    public DateTime? GuncellemeZamani { get; set; }

    public string? GuncelleyenKisi { get; set; }

    public bool SilindiMi { get; set; }

    public DateTime? SilinmeTarihi { get; set; }

    public virtual ICollection<Hastaneler> Hastaneler { get; set; } = new List<Hastaneler>();

    public virtual Ulkeler Ulke { get; set; } = null!;
}
