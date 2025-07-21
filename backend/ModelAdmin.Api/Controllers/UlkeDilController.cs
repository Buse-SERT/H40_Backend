using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AutoMapper;

using ModelAdmin.Infrastructure.Data.Context;              
using ModelAdmin.Domain.Entities;               
using ModelAdmin.Application.Dtos.UlkeDil;                 
// using ModelAdmin.Application.Interfaces; 



namespace ModelAdmin.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class UlkeDillerController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly IMapper _mapper;

    public UlkeDillerController(ApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    // GET: api/UlkeDiller
    [HttpGet]
    public async Task<ActionResult<IEnumerable<UlkeDilDto>>> GetUlkeDiller()
    {
        var list = await _context.UlkeDilleri
            .Where(x => !x.SilindiMi)
            .ToListAsync();

        return _mapper.Map<List<UlkeDilDto>>(list);
    }

    // GET: api/UlkeDiller/5
    [HttpGet("{id}")]
    public async Task<ActionResult<UlkeDilDto>> GetUlkeDil(int id)
    {
        var item = await _context.UlkeDilleri
            .FirstOrDefaultAsync(x => x.UlkeDilId == id && !x.SilindiMi);

        if (item == null)
            return NotFound();

        return _mapper.Map<UlkeDilDto>(item);
    }

    // POST: api/UlkeDiller
    [HttpPost]
    public async Task<ActionResult<UlkeDilDto>> PostUlkeDil(UlkeDilCreateDto dto)
    {
        var entity = _mapper.Map<UlkeDil>(dto);
        _context.UlkeDilleri.Add(entity);
        await _context.SaveChangesAsync();

        var result = _mapper.Map<UlkeDilDto>(entity);
        return CreatedAtAction(nameof(GetUlkeDil), new { id = result.UlkeDilId }, result);
    }

    // PUT: api/UlkeDiller/5
    [HttpPut("{id}")]
    public async Task<IActionResult> PutUlkeDil(int id, UlkeDilUpdateDto dto)
    {
        if (id != dto.UlkeDilId)
            return BadRequest("ID uyuşmazlığı");

        var existing = await _context.UlkeDilleri.FindAsync(id);
        if (existing == null || existing.SilindiMi)
            return NotFound();

        _mapper.Map(dto, existing);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    // DELETE: api/UlkeDiller/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteUlkeDil(int id)
    {
        var entity = await _context.UlkeDilleri.FindAsync(id);
        if (entity == null || entity.SilindiMi)
            return NotFound();

        entity.SilindiMi = true;
        entity.SilinmeTarihi = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        return NoContent();
    }
}

