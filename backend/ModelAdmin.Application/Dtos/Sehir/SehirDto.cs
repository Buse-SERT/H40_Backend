using System;

namespace ModelAdmin.Application.Dtos.Sehir;

public class SehirDto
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
}
