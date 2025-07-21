using System.ComponentModel.DataAnnotations;
using ModelAdmin.Application.Common;  

namespace ModelAdmin.Application.Dtos.Sehir;

public class SehirCreateDto
{
    [Required(ErrorMessage = ErrorMessages.Required)]
    public int UlkeId { get; set; }

    [Required(ErrorMessage = ErrorMessages.Required)]
    [StringLength(64, ErrorMessage = ErrorMessages.MaxLength)]
    public string SehirAdi { get; set; } = null!;

    [StringLength(64)]
    public string? BolgeAdi { get; set; }

    [StringLength(5)]
    public string? NutsAdi { get; set; }

    [StringLength(64)]
    public string? OlusturanKisi { get; set; }
}
