# Gelecekteki Audit Log Gelişimi İçin Hazırlık

| Yapı                   | Açıklama                                                                                             |
| ---------------------- | ---------------------------------------------------------------------------------------------------- |
|  `audit_log` tablosu | Tüm değişiklikleri (INSERT, UPDATE, DELETE) ayrı tabloda saklar.                                       |
|  Trigger tanımı      | Her tabloya özel `AFTER INSERT/UPDATE/DELETE` trigger tanımlanır.                                      |
|  Kullanıcı ID taşıma | `.NET` tarafında session ya da JWT ile kimliği alıp log'a eklersin.                                    |
|  JSONB kayıt         | `eski_veri` ve `yeni_veri` alanlarını `JSONB` olarak tutarsan her türlü veri yapısını kaydedebilirsin. |

Örnek audit_log tablosu:

```sql
CREATE TABLE audit_log (
    id SERIAL PRIMARY KEY,
    tablo_adi TEXT,
    islem_turu TEXT, -- 'INSERT', 'UPDATE', 'DELETE'
    veri_id INTEGER,
    eski_veri JSONB,
    yeni_veri JSONB,
    kullanici TEXT,
    islem_zamani TIMESTAMP DEFAULT now()
);
```

# Gelecekteki Dil Alanlarinin düzenlenmesi
Çok dilli desteğin daha sağlıklı yönetimi için ileride tüm tablolarda dil_adi yerine dil_id (FK) veya dil_kodu kullanımı planlanmaktadır. Şu an için dil_adi ile devam edilmektedir. dil_kodu alanı diller tablosunda tanımlanmıştır ve sistemin i18n (internationalization) dönüşümünde kullanılacaktır.