using System;
using System.Collections.Generic;

namespace ModelAdmin.Domain.Entities;

public partial class ModelSeviye
{
    public int ModelSeviyeId { get; set; }

    public int? ModelId { get; set; }

    public int? SeviyeId { get; set; }

    public DateTime OlusturmaZamani { get; set; }

    public string? OlusturanKisi { get; set; }

    public DateTime? GuncellemeZamani { get; set; }

    public string? GuncelleyenKisi { get; set; }

    public bool SilindiMi { get; set; }

    public DateTime? SilinmeTarihi { get; set; }

    public virtual Modeller? Model { get; set; }

    public virtual Seviyeler? Seviye { get; set; }
}
