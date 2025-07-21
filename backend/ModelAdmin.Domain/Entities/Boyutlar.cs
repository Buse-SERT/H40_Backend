// ModelAdmin.Api.Data.Entities/Boyutlar.cs
// ----------------------------------------
// Bu sınıf, "boyutlar" veritabanı tablosunun EF Core aracılığıyla haritalanması için kullanılır.
// Tablo, çok katmanlı (hiyerarşik) boyut yapısını ve çok dilli desteği (DilAdi) temsil eder.

using System;
using System.Collections.Generic;

namespace ModelAdmin.Domain.Entities
{
    /// <summary>
    /// Boyutlar tablosundaki her bir kaydı temsil eden varlık sınıfı.
    /// Bu sınıf, hiyerarşik (recursive) ilişkileri ve audit/soft-delete alanlarını içerir.
    /// </summary>
    public partial class Boyutlar
    {
        /// <summary>
        /// Primary Key: Boyut kaydının benzersiz kimliği.
        /// Veritabanında INTEGER/IDENTITY olarak oluşturulur.
        /// </summary>
        public int BoyutId { get; set; }

        /// <summary>
        /// Recursive FK: Bir alt boyutun üst boyutu.
        /// Eğer null ise, bu bir kök (root) boyuttur.
        /// </summary>
        public int? UstBoyutId { get; set; }

        /// <summary>
        /// Kullanıcı arayüzündeki hiyerarşi numarası.
        /// Genellikle derinlik seviyesi veya ek bir referans için kullanılır.
        /// </summary>
        public int? BoyutIdHiyerarsi { get; set; }

        /// <summary>
        /// Boyutun kullanıcıya gösterilen adı.
        /// DilAdi’ye göre farklı dillerde çevirileri olabilir.
        /// </summary>
        public string? BoyutAdi { get; set; }

        /// <summary>
        /// Admin veya kod tarafında kullanılacak kısa alias adı.
        /// Görselde veya API’de referans kodu yerine kullanılabilir.
        /// </summary>
        public string? BoyutAllias { get; set; }

        /// <summary>
        /// Boyuta ait etiketler veya kategoriler (virgülle ayrılmış).
        /// Filtreleme veya kategori göstermede yardımcı olabilir.
        /// </summary>
        public string? BoyutEtiketleri { get; set; }

        /// <summary>
        /// UI/UX amaçlı gösterim sırası veya seviye numarası.
        /// Genellikle TreeView gibi bileşenlerde kullanılır.
        /// </summary>
        public int? Hiyerarsi { get; set; }

        /// <summary>
        /// Kaydın aktiflik durumu: 0=pasif, 1=aktif, 2=taslak.
        /// API’de sade bir filtreleme yapılırken kullanılır.
        /// </summary>
        public short? Aktif { get; set; }

        /// <summary>
        /// Kaydın ait olduğu dilin kodu veya adı ("Türkçe", "English").
        /// Çok dilli destek için sorgulama ve filtreleme bu alana göre yapılır.
        /// </summary>
        public string? DilAdi { get; set; }

        /// <summary>
        /// Kayıt oluşturulma zamanı (UTC). Otomatik olarak DB tarafında DEFAULT now() ile gelir.
        /// </summary>
        public DateTime OlusturmaZamani { get; set; }

        /// <summary>
        /// Oluşturan kullanıcının kullanıcı adı veya kimliği.
        /// API’de kimlik doğrulama/authorization bilgisine göre doldurulur.
        /// </summary>
        public string? OlusturanKisi { get; set; }

        /// <summary>
        /// Kayıt güncellenme zamanı (UTC). Update işlemlerinde otomatik olarak ayarlanmalıdır.
        /// </summary>
        public DateTime? GuncellemeZamani { get; set; }

        /// <summary>
        /// Güncelleyen kullanıcının kullanıcı adı veya kimliği.
        /// API’de kimlik bilgisi ile doldurulur.
        /// </summary>
        public string? GuncelleyenKisi { get; set; }

        /// <summary>
        /// Soft-delete bayrağı: true ise silinmiş kabul edilir.
        /// Fiziksel silme yerine bu alan kullanılarak veri izlenir.
        /// </summary>
        public bool SilindiMi { get; set; }

        /// <summary>
        /// Soft-delete zamanı (UTC). Silme işleminde güncellenir.
        /// </summary>
        public DateTime? SilinmeTarihi { get; set; }

        // ----------- Navigation Properties -----------

        /// <summary>
        /// Navigasyon: Bu kaydın "BoyutIdHiyerarsi" ile işaret ettiği başka bir Boyutlar nesnesi.
        /// </summary>
        public virtual Boyutlar? BoyutIdHiyerarsiNavigation { get; set; }

        /// <summary>
        /// Navigasyon: Eslesmeler tablosu ile ilişki (1 Boyut -> N Eslesmeler).
        /// Uygulamada "Eslesmeler" üzerinden ekstra bağlantılar olabilir.
        /// </summary>
        public virtual ICollection<Eslesmeler> Eslesmeler { get; set; } = new List<Eslesmeler>();

        /// <summary>
        /// Navigasyon: "BoyutIdHiyerarsi" değeri bu kayda referans veren çocuk boyutlar.
        /// </summary>
        public virtual ICollection<Boyutlar> InverseBoyutIdHiyerarsiNavigation { get; set; } = new List<Boyutlar>();

        /// <summary>
        /// Navigasyon: "UstBoyutId" değeri bu kayda referans veren alt boyutlar (UI hiyerarşi).
        /// </summary>
        public virtual ICollection<Boyutlar> InverseUstBoyut { get; set; } = new List<Boyutlar>();

        /// <summary>
        /// Navigasyon: "UstBoyut" olarak gösterilen üst boyut nesnesi.
        /// </summary>
        public virtual Boyutlar? UstBoyut { get; set; }
    }
}
