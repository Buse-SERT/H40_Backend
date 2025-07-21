// ModelAdmin.Domain/Entities/Eslesmeler.cs
// -----------------------------------------------------------------------------
// Dosya: Eslesmeler.cs
// Amaç: Model bileşenlerinin (boyut, kriter, gösterge, seviye) kullanıcı türü
// ve cevaplarla olan eşleşmesini temsil eder. Bu eşleşmeler sayesinde
// modelin hangi kısmının hangi kullanıcıya ne şekilde gösterileceği belirlenir.
//
// Kullanım Yerleri:
// - EF Core: Veritabanı işlemlerinde tablo karşılığı olarak kullanılır.
// - React Frontend: Model detaylarını göstermek, eşleştirmeleri listelemek,
//   filtrelemek ve yönetmek için ihtiyaç duyulan verileri sağlar.
// -----------------------------------------------------------------------------

using System;
using System.Collections.Generic;

namespace ModelAdmin.Domain.Entities;

public partial class Eslesmeler
{
    public int EslesmeId { get; set; }

    public int? ModelId { get; set; }

    public int? BoyutId { get; set; }

    public int? KriterId { get; set; }

    public int? SeviyeId { get; set; }

    public int? GostergeId { get; set; }

    public int? GostergeCevapId { get; set; }

    public int? GostergeCevabinaOnerilerId { get; set; }

    public int? KullaniciTuruId { get; set; }

    public string? Turu { get; set; }

    public int? Agirligi { get; set; }

    public short? GosterimSirasi { get; set; }

    public string? Aciklama { get; set; }

    public short? Aktif { get; set; }

    public DateTime OlusturmaZamani { get; set; }

    public string? OlusturanKisi { get; set; }

    public DateTime? GuncellemeZamani { get; set; }

    public string? GuncelleyenKisi { get; set; }

    public bool SilindiMi { get; set; }

    public DateTime? SilinmeTarihi { get; set; }

    public virtual Boyutlar? Boyut { get; set; }

    public virtual Gostergeler? Gosterge { get; set; }

    public virtual GostergeCevabinaOneriler? GostergeCevabinaOneriler { get; set; }

    public virtual GostergeCevaplari? GostergeCevap { get; set; }

    public virtual ICollection<KarsilanmaDuzeyi> KarsilanmaDuzeyi { get; set; } = new List<KarsilanmaDuzeyi>();

    public virtual Kriterler? Kriter { get; set; }

    public virtual KullaniciTurleri? KullaniciTuru { get; set; }

    public virtual Modeller? Model { get; set; }

    public virtual Seviyeler? Seviye { get; set; }
}
