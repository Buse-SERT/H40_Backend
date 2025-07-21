using System;
using System.Collections.Generic;

namespace ModelAdmin.Domain.Entities;

public partial class Ulkeler
{
    public int UlkeId { get; set; }

    public string UlkeAdi { get; set; } = null!;

    public string? UlkeKodu { get; set; }

    public DateTime OlusturmaZamani { get; set; }

    public string? OlusturanKisi { get; set; }

    public DateTime? GuncellemeZamani { get; set; }

    public string? GuncelleyenKisi { get; set; }

    public bool SilindiMi { get; set; }

    public DateTime? SilinmeTarihi { get; set; }

    public virtual ICollection<Hastaneler> Hastaneler { get; set; } = new List<Hastaneler>();

    public virtual ICollection<Kullanicilar> Kullanicilar { get; set; } = new List<Kullanicilar>();

    public virtual ICollection<ModelUlke> ModelUlke { get; set; } = new List<ModelUlke>();

    public virtual ICollection<Sehirler> Sehirler { get; set; } = new List<Sehirler>();

    public virtual ICollection<UlkeDil> UlkeDil { get; set; } = new List<UlkeDil>();
}
