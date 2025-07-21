using System;
using System.Collections.Generic;

namespace ModelAdmin.Domain.Entities;

public partial class ModelUlke
{
    public int ModelUlkeId { get; set; }

    public int? UlkeId { get; set; }

    public int? ModelId { get; set; }

    public DateTime? DevreyeAlmaTarihi { get; set; }

    public string? DilAdi { get; set; }

    public bool? Aktif { get; set; }

    public DateTime OlusturmaZamani { get; set; }

    public string? OlusturanKisi { get; set; }

    public DateTime? GuncellemeZamani { get; set; }

    public string? GuncelleyenKisi { get; set; }

    public bool SilindiMi { get; set; }

    public DateTime? SilinmeTarihi { get; set; }

    public virtual Modeller? Model { get; set; }

    public virtual Ulkeler? Ulke { get; set; }
}
