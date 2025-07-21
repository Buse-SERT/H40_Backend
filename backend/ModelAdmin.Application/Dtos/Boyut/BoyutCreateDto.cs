// ModelAdmin.Api.Dtos.Boyut/BoyutCreateDto.cs
// -------------------------------------------------
// Bu DTO, API'ye yeni bir "Boyut" eklenmesi (Create) için kullanılır.
// DataAnnotations ile server-side validasyon sağlar ve React formu
// geliştirirken placeholder/label önerilerini yorum satırlarında içerir.

using System.ComponentModel.DataAnnotations;
using ModelAdmin.Application.Common;   // ErrorMessages sabitlerini kullanmak için

namespace ModelAdmin.Application.Dtos.Boyut;

/// <summary>
/// Yeni boyut oluşturma isteği için gereken alanları taşır.
/// </summary>
public class BoyutCreateDto
{
    /// <summary>
    /// Üst boyutun ID'si. Null ise kök boyut kabul edilir.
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
    /// Boyutun kullanıcıya gösterilecek adı.
    /// React form:
    ///   <input placeholder="Boyut adını girin" />
    /// </summary>
    [Required(ErrorMessage = ErrorMessages.Required)]
    [StringLength(255, MinimumLength = 3, ErrorMessage = ErrorMessages.MaxLength)]
    public string BoyutAdi { get; set; } = null!;

    /// <summary>
    /// Kısa alias adı (örneğin kod referansı).
    /// React form:
    ///   <input placeholder="Alias adını girin (opsiyonel)" />
    /// </summary>
    [StringLength(255, ErrorMessage = ErrorMessages.MaxLength)]
    public string? BoyutAllias { get; set; }

    /// <summary>
    /// Boyuta ait etiketler (virgülle ayrılmış).
    /// React form:
    ///   <input placeholder="Etiketleri virgülle ayırarak girin" />
    /// </summary>
    public string? BoyutEtiketleri { get; set; }

    /// <summary>
    /// Görsel seviye numarası (TreeView seviyesi).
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
    /// Kayıt dili (örn. "Türkçe", "English").
    /// React form:
    ///   <select placeholder="Dil seçin">…</select>
    /// </summary>
    [StringLength(64, ErrorMessage = ErrorMessages.MaxLength)]
    public string? DilAdi { get; set; }
}

