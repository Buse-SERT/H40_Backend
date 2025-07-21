using System;
using System.Collections.Generic;

namespace ModelAdmin.Domain.Entities;

public partial class UlkeDil
{
    public int UlkeDilId { get; set; }

    public int? UlkeId { get; set; }

    public int? DilId { get; set; }

    public bool? Varsayilan { get; set; }

    public DateTime OlusturmaZamani { get; set; }

    public string? OlusturanKisi { get; set; }

    public DateTime? GuncellemeZamani { get; set; }

    public string? GuncelleyenKisi { get; set; }

    public bool SilindiMi { get; set; }

    public DateTime? SilinmeTarihi { get; set; }

    public virtual Diller? Dil { get; set; }

    public virtual Ulkeler? Ulke { get; set; }
}
