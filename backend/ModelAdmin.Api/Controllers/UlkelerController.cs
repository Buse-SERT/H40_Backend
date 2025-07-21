using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

using ModelAdmin.Infrastructure.Data.Context;              
using ModelAdmin.Domain.Entities;               
using ModelAdmin.Application.Dtos.Ulke;                 
// using ModelAdmin.Application.Interfaces; 


namespace ModelAdmin.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UlkelerController : ControllerBase
{
    private readonly ApplicationDbContext _ctx;
    private readonly IMapper _mapper;

    public UlkelerController(ApplicationDbContext ctx, IMapper mapper)
    {
        _ctx = ctx;
        _mapper = mapper;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<UlkeDto>>> GetUlkeler()
    {
        var list = await _ctx.Ulkeler
            .Where(u => !u.SilindiMi)
            .ToListAsync();

        return _mapper.Map<List<UlkeDto>>(list);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<UlkeDto>> GetUlke(int id)
    {
        var ulke = await _ctx.Ulkeler
            .FirstOrDefaultAsync(u => u.UlkeId == id && !u.SilindiMi);

        if (ulke == null)
            return NotFound();

        return _mapper.Map<UlkeDto>(ulke);
    }

    [HttpPost]
    public async Task<ActionResult<UlkeDto>> PostUlke(UlkeCreateDto dto)
    {
        var entity = _mapper.Map<Ulkeler>(dto);
        _ctx.Ulkeler.Add(entity);
        await _ctx.SaveChangesAsync();

        var resultDto = _mapper.Map<UlkeDto>(entity);
        return CreatedAtAction(nameof(GetUlke), new { id = resultDto.UlkeId }, resultDto);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> PutUlke(int id, UlkeUpdateDto dto)
    {
        if (id != dto.UlkeId)
            return BadRequest("ID uyuşmazlığı");

        var existing = await _ctx.Ulkeler.FindAsync(id);
        if (existing == null || existing.SilindiMi)
            return NotFound();

        _mapper.Map(dto, existing);
        await _ctx.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteUlke(int id)
    {
        var entity = await _ctx.Ulkeler.FindAsync(id);
        if (entity == null || entity.SilindiMi)
            return NotFound();

        entity.SilindiMi = true;
        entity.SilinmeTarihi = DateTime.UtcNow;

        await _ctx.SaveChangesAsync();
        return NoContent();
    }
}
