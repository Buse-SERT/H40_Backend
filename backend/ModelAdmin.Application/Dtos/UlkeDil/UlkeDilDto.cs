namespace ModelAdmin.Application.Dtos.UlkeDil;

public class UlkeDilDto
{
    public int UlkeDilId { get; set; }
    public int? UlkeId { get; set; }
    public int? DilId { get; set; }
    public bool? Varsayilan { get; set; }

    public DateTime OlusturmaZamani { get; set; }
    public string? OlusturanKisi { get; set; }
    public DateTime? GuncellemeZamani { get; set; }
    public string? GuncelleyenKisi { get; set; }
}
