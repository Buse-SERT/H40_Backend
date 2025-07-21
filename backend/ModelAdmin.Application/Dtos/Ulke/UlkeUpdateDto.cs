using System.ComponentModel.DataAnnotations;
using ModelAdmin.Application.Common;  

namespace ModelAdmin.Application.Dtos.Ulke;

public class UlkeUpdateDto
{
    [Required(ErrorMessage = ErrorMessages.Required)]
    public int UlkeId { get; set; }

    [Required(ErrorMessage = ErrorMessages.Required)]
    [StringLength(64, ErrorMessage = ErrorMessages.MaxLength)]
    public string UlkeAdi { get; set; } = null!;

    [StringLength(8, ErrorMessage = ErrorMessages.MaxLength)]
    public string? UlkeKodu { get; set; }

    [StringLength(64, ErrorMessage = ErrorMessages.MaxLength)]
    public string? GuncelleyenKisi { get; set; }
}
