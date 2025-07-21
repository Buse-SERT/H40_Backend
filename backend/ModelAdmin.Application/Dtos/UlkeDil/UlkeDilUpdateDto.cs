using System.ComponentModel.DataAnnotations;
using ModelAdmin.Application.Common;  

namespace ModelAdmin.Application.Dtos.UlkeDil;

public class UlkeDilUpdateDto
{
    [Required(ErrorMessage = ErrorMessages.Required)]
    public int UlkeDilId { get; set; }

    [Required(ErrorMessage = ErrorMessages.Required)]
    public int UlkeId { get; set; }

    [Required(ErrorMessage = ErrorMessages.Required)]
    public int DilId { get; set; }

    public bool? Varsayilan { get; set; }

    [StringLength(64)]
    public string? GuncelleyenKisi { get; set; }
}
