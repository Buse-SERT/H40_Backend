using System.ComponentModel.DataAnnotations;
using ModelAdmin.Application.Common;  

namespace ModelAdmin.Application.Dtos.Ulke;

public class UlkeCreateDto
{
    [Required(ErrorMessage = ErrorMessages.Required)]
    [StringLength(64, ErrorMessage = ErrorMessages.MaxLength)]
    public string UlkeAdi { get; set; } = null!;

    [StringLength(8, ErrorMessage = ErrorMessages.MaxLength)]
    public string? UlkeKodu { get; set; }

    [StringLength(64, ErrorMessage = ErrorMessages.MaxLength)]
    public string? OlusturanKisi { get; set; }
}
