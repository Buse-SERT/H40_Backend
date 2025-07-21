// ModelAdmin.Infrastructure/Services/EslesmeService.cs
// -----------------------------------------------------------------------------
// EslesmeService sınıfı, IEslesmeService arayüzünü implement eden, eşleşme işlemlerine dair servis katmanını temsil eder.
// Veritabanı işlemleri Entity Framework ile yapılır ve AutoMapper ile DTO dönüşümleri sağlanır.
// -----------------------------------------------------------------------------


using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using AutoMapper;
using ModelAdmin.Infrastructure.Data.Context;
using ModelAdmin.Application.Dtos.Eslesme;
using ModelAdmin.Application.Interfaces;

namespace ModelAdmin.Infrastructure.Services
{
    public class EslesmeService : IEslesmeService
    {
        // Veritabanı erişimi için DbContext
        private readonly ApplicationDbContext _context;
        // Varlıklar ile DTO'lar arasında dönüşüm için AutoMapper
        private readonly IMapper _mapper;

        // Constructor - bağımlılıkları alır (DbContext ve Mapper)
        public EslesmeService(ApplicationDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        // Tüm eşleşmeleri (soft delete olmayan) temel DTO ile döner. (sade veri)
        public async Task<List<EslesmeDto>> GetAllAsync()
        {
            var data = await _context.Eslesmeler
                .Where(e => !e.SilindiMi)
                .ToListAsync();

            return _mapper.Map<List<EslesmeDto>>(data);
        }

        // Tüm eşleşmeleri JOIN'li DTO ile döner. (detaylı veri)
        public async Task<List<EslesmeListDto>> GetListAsync()
        {
            var list = await _context.Eslesmeler
                .Include(e => e.Model)
                .Include(e => e.Boyut)
                .Include(e => e.Kriter)
                .Include(e => e.Gosterge)
                .Include(e => e.GostergeCevap)
                .Include(e => e.GostergeCevabinaOneriler)
                .Include(e => e.KullaniciTuru)
                .Include(e => e.Seviye)
                .Where(e => !e.SilindiMi)
                .ToListAsync();

            return _mapper.Map<List<EslesmeListDto>>(list);
        }

        // Belirli bir eşleşmeyi (temel alanlarıyla) ID’ye göre getirir.
        public async Task<EslesmeDto?> GetByIdAsync(int id)
        {
            var entity = await _context.Eslesmeler.FindAsync(id);
            return entity == null ? null : _mapper.Map<EslesmeDto>(entity);
        }

        // Belirli bir modelin tüm eşleşmelerini (temel alanlarıyla) getirir.
        public async Task<List<EslesmeDto>> GetByModelIdAsync(int modelId)
        {
            var list = await _context.Eslesmeler
                .Where(e => e.ModelId == modelId && !e.SilindiMi)
                .ToListAsync();

            return _mapper.Map<List<EslesmeDto>>(list);
        }

        // Tüm eşleşmeleri detaylı bilgiyle (JOIN’li: model, boyut, kriter adları vs.) birlikte getirir.
        public async Task<List<EslesmeListDto>> GetAllWithDetailsAsync()
        {
            return await GetListAsync();
        }

        // Belirli bir eşleşmeyi, detaylı bilgilerle birlikte (JOIN’li) ID’ye göre getirir.
        public async Task<EslesmeListDto?> GetWithDetailsByIdAsync(int id)
        {
            var entity = await _context.Eslesmeler
                .Include(e => e.Model)
                .Include(e => e.Boyut)
                .Include(e => e.Kriter)
                .Include(e => e.Gosterge)
                .Include(e => e.GostergeCevap)
                .Include(e => e.GostergeCevabinaOneriler)
                .Include(e => e.KullaniciTuru)
                .Include(e => e.Seviye)
                
                .FirstOrDefaultAsync(e => e.EslesmeId == id && !e.SilindiMi);

            return entity == null ? null : _mapper.Map<EslesmeListDto>(entity);
        }


        // Filtre kriterlerine göre (model, kriter, dil vs.) detaylı eşleşme listesini getirir.
        public async Task<List<EslesmeListDto>> GetFilteredAsync(EslesmeFilterDto filter)
        {
            var query = _context.Eslesmeler
                .Include(e => e.Model)
                .Include(e => e.Boyut)
                .Include(e => e.Kriter)
                .Include(e => e.Gosterge)
                .Include(e => e.GostergeCevap)
                .Include(e => e.GostergeCevabinaOneriler)
                .Include(e => e.KullaniciTuru)
                .Include(e => e.Seviye)
                .Where(e => !e.SilindiMi)
                .AsQueryable();

            if (filter.ModelId.HasValue)
                query = query.Where(e => e.ModelId == filter.ModelId);

            if (filter.BoyutId.HasValue)
                query = query.Where(e => e.BoyutId == filter.BoyutId);

            if (filter.KriterId.HasValue)
                query = query.Where(e => e.KriterId == filter.KriterId);

            if (filter.GostergeId.HasValue)
                query = query.Where(e => e.GostergeId == filter.GostergeId);

            if (filter.Aktif.HasValue)
                query = query.Where(e => e.Aktif == filter.Aktif);

            if (!string.IsNullOrEmpty(filter.AnahtarKelime))
            {
                var keyword = filter.AnahtarKelime;

                query = query.Where(e =>
                    (e.Model != null && (
                        e.Model.ModelResmiAdi.Contains(keyword) ||
                        e.Model.ModelAliasAdi.Contains(keyword)
                    )) ||
                    (e.Boyut != null && (
                        e.Boyut.BoyutAdi.Contains(keyword) ||
                        e.Boyut.BoyutAllias.Contains(keyword)
                    )) ||
                    (e.Kriter != null && (
                        e.Kriter.KriterAdi.Contains(keyword) ||
                        e.Kriter.KriterAlias.Contains(keyword)
                    )) ||
                    (e.Gosterge != null && (
                        e.Gosterge.GostergeAdi.Contains(keyword) ||
                        e.Gosterge.GostergeAllias.Contains(keyword)
                    ))
                );
            }

            var result = await query.ToListAsync();
            return _mapper.Map<List<EslesmeListDto>>(result);
        }

    }
}
