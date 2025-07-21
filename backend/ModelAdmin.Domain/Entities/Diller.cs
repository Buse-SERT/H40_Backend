// ModelAdmin.Api.Data.Entities.Diller.cs
// Bu sinif database deki diller tablosunu ef core ile map eder.

using System;
using System.Collections.Generic;

namespace ModelAdmin.Domain.Entities;


public partial class Diller
{
    public int DilId { get; set; }

    public string DilAdi { get; set; } = null!;

    public string? DilKodu { get; set; }

    public DateTime OlusturmaZamani { get; set; }

    public string? OlusturanKisi { get; set; }

    public DateTime? GuncellemeZamani { get; set; }

    public string? GuncelleyenKisi { get; set; }

    public bool SilindiMi { get; set; }

    public DateTime? SilinmeTarihi { get; set; }

    public virtual ICollection<UlkeDil> UlkeDil { get; set; } = new List<UlkeDil>();
}
