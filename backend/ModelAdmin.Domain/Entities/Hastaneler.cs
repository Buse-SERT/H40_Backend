using System;
using System.Collections.Generic;

namespace ModelAdmin.Domain.Entities;

public partial class Hastaneler
{
    public int HastaneId { get; set; }

    public int? UlkeId { get; set; }

    public int? SehirId { get; set; }

    public int? HastaneTuruId { get; set; }

    public string? HastaneAdi { get; set; }

    public short? KurulusYili { get; set; }

    public bool? HastaneEczanesi { get; set; }

    public bool? AyaktanTedavi { get; set; }

    public bool? YatarakTedavi { get; set; }

    public short? YatakSayisi { get; set; }

    public bool? AcilServis { get; set; }

    public string? AcilServisSeviyesi { get; set; }

    public bool? Ybu { get; set; }

    public short? YbuYatakSayisi { get; set; }

    public string? YbuSeviyesi { get; set; }

    public bool? Aktif { get; set; }

    public DateTime OlusturmaZamani { get; set; }

    public string? OlusturanKisi { get; set; }

    public DateTime? GuncellemeZamani { get; set; }

    public string? GuncelleyenKisi { get; set; }

    public bool SilindiMi { get; set; }

    public DateTime? SilinmeTarihi { get; set; }

    public virtual ICollection<HastaneModel> HastaneModel { get; set; } = new List<HastaneModel>();

    public virtual HastaneTurleri? HastaneTuru { get; set; }

    public virtual Sehirler? Sehir { get; set; }

    public virtual Ulkeler? Ulke { get; set; }
}
