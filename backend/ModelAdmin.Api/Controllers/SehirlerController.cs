using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AutoMapper;



using ModelAdmin.Infrastructure.Data.Context;            
using ModelAdmin.Domain.Entities;               
using ModelAdmin.Application.Dtos.Sehir;                 
// using ModelAdmin.Application.Interfaces; 


namespace ModelAdmin.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class SehirlerController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly IMapper _mapper;

    public SehirlerController(ApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    // GET: api/Sehirler
    [HttpGet]
    public async Task<ActionResult<IEnumerable<SehirDto>>> GetSehirler()
    {
        var sehirler = await _context.Sehirler
            .Where(s => !s.SilindiMi)
            .ToListAsync();

        return _mapper.Map<List<SehirDto>>(sehirler);
    }

    // GET: api/Sehirler/5
    [HttpGet("{id}")]
    public async Task<ActionResult<SehirDto>> GetSehir(int id)
    {
        var sehir = await _context.Sehirler
            .FirstOrDefaultAsync(s => s.SehirId == id && !s.SilindiMi);

        if (sehir == null)
            return NotFound();

        return _mapper.Map<SehirDto>(sehir);
    }

    // POST: api/Sehirler
    [HttpPost]
    public async Task<ActionResult<SehirDto>> PostSehir(SehirCreateDto dto)
    {
        var entity = _mapper.Map<Sehirler>(dto);
        _context.Sehirler.Add(entity);
        await _context.SaveChangesAsync();

        var resultDto = _mapper.Map<SehirDto>(entity);
        return CreatedAtAction(nameof(GetSehir), new { id = resultDto.SehirId }, resultDto);
    }

    // PUT: api/Sehirler/5
    [HttpPut("{id}")]
    public async Task<IActionResult> PutSehir(int id, SehirUpdateDto dto)
    {
        if (id != dto.SehirId)
            return BadRequest("ID uyuşmazlığı");

        var existing = await _context.Sehirler.FindAsync(id);
        if (existing == null || existing.SilindiMi)
            return NotFound();

        _mapper.Map(dto, existing);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    // DELETE: api/Sehirler/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteSehir(int id)
    {
        var entity = await _context.Sehirler.FindAsync(id);
        if (entity == null || entity.SilindiMi)
            return NotFound();

        entity.SilindiMi = true;
        entity.SilinmeTarihi = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return NoContent();
    }
}

