// ModelAdmin.Application/Dtos/Eslesme/ModelNavigasyonDto.cs
// -----------------------------------------------------------------------------
// Bu DTO, modelin iç yapısını ağaç (tree view) şeklinde sunmak için kullanılır.
// Model → Boyut → Kriter → Gösterge ilişkisini hiyerarşik olarak frontend’e taşır.
// ModelNavigasyonu ekranı gibi yapılarda, kullanıcı modelin tüm bileşenlerini
// katmanlı şekilde görüp etkileşim kurabilir.
// -----------------------------------------------------------------------------

using System;
using System.Collections.Generic;

namespace ModelAdmin.Application.Dtos.Eslesme;

public class ModelNavigasyonDto
{
    public int ModelId { get; set; }
    public string ModelAdi { get; set; } = string.Empty;
    public List<BoyutNavigasyonDto> Boyutlar { get; set; } = new();
}

public class BoyutNavigasyonDto
{
    public int BoyutId { get; set; }
    public string BoyutAdi { get; set; } = string.Empty;
    public List<KriterNavigasyonDto> Kriterler { get; set; } = new();
}

public class KriterNavigasyonDto
{
    public int KriterId { get; set; }
    public string KriterAdi { get; set; } = string.Empty;
    public List<GostergeNavigasyonDto> Gostergeler { get; set; } = new();
}

public class GostergeNavigasyonDto
{
    public int GostergeId { get; set; }
    public string GostergeAdi { get; set; } = string.Empty;
    public int EslesmeId { get; set; }
    public short Aktif { get; set; }
}
