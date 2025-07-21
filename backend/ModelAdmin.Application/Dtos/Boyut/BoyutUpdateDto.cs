// ModelAdmin.Api.Dtos.Boyut/BoyutUpdateDto.cs
// -------------------------------------------------
// Bu DTO, mevcut bir "Boyut" kaydını güncelleme (Update) için kullanılır.
// DataAnnotations ile server-side validasyon sağlar ve React formu
// geliştirirken placeholder/label önerilerini yorum satırlarında içerir.

using System.ComponentModel.DataAnnotations;
using ModelAdmin.Application.Common;  

namespace ModelAdmin.Application.Dtos.Boyut;

/// <summary>
/// Mevcut boyut kaydının güncellenmesi için gereken alanları taşır.
/// İstemciden gelen verilerin doğruluğunu DataAnnotations ile kontrol eder.
/// </summary>
public class BoyutUpdateDto
{
    /// <summary>
    /// Üst boyutun ID'si. Null ise kök boyut olarak kalır.
    /// React form:
    ///   <select placeholder="Üst boyutu seçin">…</select>
    /// </summary>
    public int? UstBoyutId { get; set; }

    /// <summary>
    /// UI hiyerarşi numarası.
    /// React form:
    ///   <input type="number" placeholder="Hiyerarşi seviyesini girin" />
    /// </summary>
    public int? BoyutIdHiyerarsi { get; set; }

    /// <summary>
    /// Boyutun kullanıcıya gösterilen yeni adı.
    /// React form:
    ///   <input placeholder="Boyut adını girin" />
    /// </summary>
    [Required(ErrorMessage = ErrorMessages.Required)]
    [StringLength(255, MinimumLength = 3, ErrorMessage = ErrorMessages.MaxLength)]
    public string BoyutAdi { get; set; } = null!;

    /// <summary>
    /// Kısa alias adı (opsiyonel).
    /// React form:
    ///   <input placeholder="Alias adını girin (opsiyonel)" />
    /// </summary>
    [StringLength(255, ErrorMessage = ErrorMessages.MaxLength)]
    public string? BoyutAllias { get; set; }

    /// <summary>
    /// Boyuta ait etiketler.
    /// React form:
    ///   <input placeholder="Etiketleri virgülle ayırarak girin" />
    /// </summary>
    public string? BoyutEtiketleri { get; set; }

    /// <summary>
    /// Görsel seviye numarası.
    /// React form:
    ///   <input type="number" placeholder="Seviye numarasını girin" />
    /// </summary>
    public int? Hiyerarsi { get; set; }

    /// <summary>
    /// Aktiflik durumu: 0=Pasif, 1=Aktif, 2=Taslak.
    /// React form:
    ///   <select>
    ///     <option value="0">Pasif</option>
    ///     <option value="1">Aktif</option>
    ///     <option value="2">Taslak</option>
    ///   </select>
    /// </summary>
    public short? Aktif { get; set; }

    /// <summary>
    /// Kayıt dili.
    /// React form:
    ///   <select placeholder="Dil seçin">…</select>
    /// </summary>
    [StringLength(64, ErrorMessage = ErrorMessages.MaxLength)]
    public string? DilAdi { get; set; }
}

