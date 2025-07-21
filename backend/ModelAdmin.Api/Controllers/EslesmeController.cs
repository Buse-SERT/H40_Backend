// ModelAdmin.Api/Controllers/EslesmeController.cs
// -----------------------------------------------------------------------------
//  Katman: API (Sunum Katmanı)
// Amaç:
//   Bu dosya, Eşleşme (Model-Boyut-Kriter-Gösterge ve ilişkili yapılar) sistemine
//   ait API uç noktalarını tanımlar. Kullanıcılardan gelen HTTP isteklerini alır,
//   IEslesmeService aracılığıyla ilgili iş mantığını çalıştırır ve uygun HTTP yanıtını döner.
//
// Kullanıldığı yerler:
//   - React tabanlı frontend uygulaması, eşleşmeleri listelemek, filtrelemek veya detaylarını görmek için bu controller’a istek gönderir.
//   - Get, GetById ve filtreleme işlemleri bu controller üzerinden gerçekleştirilir.
//
//  Temel Görevleri:
//   - Eşleşme kayıtlarını listeleme (`GET api/eslesme`)
//   - ID ile eşleşme getirme (`GET api/eslesme/{id}`)
//   - Filtreleme kriterlerine göre eşleşme listesi döndürme (`POST api/eslesme/filtered`)
//
//  Kullandığı Yapılar:
//   - IEslesmeService: İş mantığını yürüten servis katmanına erişim sağlar.
//   - DTO (EslesmeListDto, EslesmeFilterDto): API ile dış dünya arasındaki veri aktarımını sağlar.
//   - AutoMapper: Entity ile DTO arasında otomatik dönüşüm yapar.
//
//  Clean Architecture Bağlantısı:
//   [Controller] → [Service (IEslesmeService)] → [Repository / DbContext]
// -----------------------------------------------------------------------------


using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;         // Controller sınıfı, [ApiController], IActionResult gibi yapılar burada tanımlı.
using Microsoft.EntityFrameworkCore;    // Asenkron veritabanı işlemleri için EF Core metotlarını kullanmak adına.
using AutoMapper;                       // Entity ↔ DTO dönüşümleri için kullanılır.
using ModelAdmin.Infrastructure.Data.Context;   // DbContext'e erişim sağlar (genellikle burada direkt kullanılmaz, servis katmanında kullanılır).
using ModelAdmin.Domain.Entities;      // Eslesmeler gibi Entity tanımları burada yer alır.
using ModelAdmin.Application.Dtos.Eslesme;      // Dışarıya veri taşımak için kullanılan DTO nesneleri burada tanımlıdır.
using ModelAdmin.Application.Interfaces;        // IEslesmeService arayüzü burada yer alır.



namespace ModelAdmin.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EslesmeController : ControllerBase
{
    private readonly IEslesmeService _eslesmeService;

    public EslesmeController(IEslesmeService eslesmeService)
    {
        _eslesmeService = eslesmeService;
    }

    [HttpPost("filtered")]
    public async Task<IActionResult> GetFiltered([FromBody] EslesmeFilterDto filter)
    {
        var result = await _eslesmeService.GetFilteredAsync(filter);
        return Ok(result);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _eslesmeService.GetAllWithDetailsAsync();
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _eslesmeService.GetWithDetailsByIdAsync(id);
        if (result == null) return NotFound();
        return Ok(result);
    }
}
