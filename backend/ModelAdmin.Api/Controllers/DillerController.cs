using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AutoMapper;



using ModelAdmin.Infrastructure.Data.Context;               // ApplicationDbContext (DbContext) sınıfına erişim için. Veritabanı ile konuşan ana bileşendir.
using ModelAdmin.Domain.Entities;                // Boyutlar veritabanı varlık (entity) sınıfına erişim için. Tablonun C# karşılığıdır.
using ModelAdmin.Application.Dtos.Dil;                   // BoyutDto, BoyutCreateDto, BoyutUpdateDto gibi Veri Taşıma Nesneleri'ne (DTO) erişim için.
// using ModelAdmin.Application.Interfaces;  

namespace ModelAdmin.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class DillerController : ControllerBase
{
    private readonly ApplicationDbContext _ctx;
    private readonly IMapper _mapper;

    public DillerController(ApplicationDbContext ctx, IMapper mapper)
    {
        _ctx = ctx;
        _mapper = mapper;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<DilDto>>> GetDiller()
    {
        var list = await _ctx.Diller
            .Where(d => !d.SilindiMi)
            .ToListAsync();

        return _mapper.Map<List<DilDto>>(list);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<DilDto>> GetDil(int id)
    {
        var dil = await _ctx.Diller
            .FirstOrDefaultAsync(d => d.DilId == id && !d.SilindiMi);

        if (dil == null)
            return NotFound();

        return _mapper.Map<DilDto>(dil);
    }

    [HttpPost]
    public async Task<ActionResult<DilDto>> PostDil(DilCreateDto dto)
    {
        var entity = _mapper.Map<Diller>(dto);
        _ctx.Diller.Add(entity);
        await _ctx.SaveChangesAsync();

        var resultDto = _mapper.Map<DilDto>(entity);
        return CreatedAtAction(nameof(GetDil), new { id = resultDto.DilId }, resultDto);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> PutDil(int id, DilUpdateDto dto)
    {
        if (id != dto.DilId)
            return BadRequest("ID uyuşmazlığı");

        var existing = await _ctx.Diller.FindAsync(id);
        if (existing == null || existing.SilindiMi)
            return NotFound();

        _mapper.Map(dto, existing);
        await _ctx.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteDil(int id)
    {
        var entity = await _ctx.Diller.FindAsync(id);
        if (entity == null || entity.SilindiMi)
            return NotFound();

        entity.SilindiMi = true;
        entity.SilinmeTarihi = DateTime.UtcNow;

        await _ctx.SaveChangesAsync();
        return NoContent();
    }
}
