// ModelAdmin.Api.DTOs.Dil.DilDto.cs
// Bu DTO diller sınıfının API uzerinden gonderilecek versiyonu icin kullanilir.

using System;
using System.Collections.Generic;

namespace ModelAdmin.Application.Dtos.Dil;



public class DilDto
{
    public int DilId { get; set; }

    public string DilAdi { get; set; } = null!;
    // [React: Listeleme ekranı ve formlarda gösterilecek]

    public string? DilKodu { get; set; }
    // [React: Opsiyonel gösterim; örn. ISO kodu gibi]

    public DateTime OlusturmaZamani { get; set; }
    // [React: Sadece detay görünüm veya admin ekranında]

    public string? OlusturanKisi { get; set; }
    // [React: Admin sekmesinde, kullanıcıya gösterilmez]

    public DateTime? GuncellemeZamani { get; set; }
    public string? GuncelleyenKisi { get; set; }
}

