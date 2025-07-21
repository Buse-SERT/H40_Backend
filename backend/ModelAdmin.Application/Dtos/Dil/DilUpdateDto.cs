using System.ComponentModel.DataAnnotations;
using ModelAdmin.Application.Common;  

namespace ModelAdmin.Application.Dtos.Dil;


public class DilUpdateDto
{
    // 🧷 React: Güncelleme için ID (hidden input ile formda olabilir)
    [Required(ErrorMessage = ErrorMessages.Required)]
    public int DilId { get; set; }

    //  React: Dil adı (zorunlu)
    [Required(ErrorMessage = ErrorMessages.Required)]
    [StringLength(64, ErrorMessage = ErrorMessages.MaxLength)]
    public string DilAdi { get; set; } = null!;

    //  React: Dil kodu (isteğe bağlı)
    [StringLength(16, ErrorMessage = ErrorMessages.MaxLength)]
    public string? DilKodu { get; set; }

    //  React: Güncelleyen kişi (isteğe bağlı, otomatik alınabilir)
    [StringLength(64, ErrorMessage = ErrorMessages.MaxLength)]
    public string? GuncelleyenKisi { get; set; }

    //  React için: input alanları
}

