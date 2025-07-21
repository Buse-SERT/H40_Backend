using System.ComponentModel.DataAnnotations;
using ModelAdmin.Application.Common;  

namespace ModelAdmin.Application.Dtos.Dil;


public class DilCreateDto
{
    //  React Form Alanı: Dil Adı (zorunlu)
    [Required(ErrorMessage = ErrorMessages.Required)]
    [StringLength(64, ErrorMessage = ErrorMessages.MaxLength)]
    public string DilAdi { get; set; } = null!;

    //  React Form Alanı: Dil Kodu (opsiyonel, örn: "tr", "en")
    [StringLength(16, ErrorMessage = ErrorMessages.MaxLength)]
    public string? DilKodu { get; set; }

    //  React Form Alanı: Oluşturan Kişi (isteğe bağlı otomatik dolacak)
    [StringLength(64, ErrorMessage = ErrorMessages.MaxLength)]
    public string? OlusturanKisi { get; set; }
}

