using System;

namespace ModelAdmin.Application.Dtos.Ulke;

public class UlkeDto
{
    public int UlkeId { get; set; }

    // React: Form ve listeleme için zorunlu alan
    public string UlkeAdi { get; set; } = null!;

    // React: Opsiyonel (örn. ISO kodu)
    public string? UlkeKodu { get; set; }

    // React: Detay görünümde gösterilebilir
    public DateTime OlusturmaZamani { get; set; }

    // React: Sadece admin panelde görünür
    public string? OlusturanKisi { get; set; }

    public DateTime? GuncellemeZamani { get; set; }
    public string? GuncelleyenKisi { get; set; }
}
