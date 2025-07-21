using System;
using System.Collections.Generic;

namespace ModelAdmin.Domain.Entities;

public partial class ModelTurleri
{
    public int ModelTuruId { get; set; }

    public string? ModelTuruAdi { get; set; }

    public DateTime OlusturmaZamani { get; set; }

    public string? OlusturanKisi { get; set; }

    public DateTime? GuncellemeZamani { get; set; }

    public string? GuncelleyenKisi { get; set; }

    public bool SilindiMi { get; set; }

    public DateTime? SilinmeTarihi { get; set; }

    public virtual ICollection<Modeller> Modeller { get; set; } = new List<Modeller>();
}
