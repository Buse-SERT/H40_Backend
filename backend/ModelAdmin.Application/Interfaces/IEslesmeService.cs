// ModelAdmin.Application/Interfaces/IEslesmeService.cs
// -----------------------------------------------------------------------------
// Bu interface, Eşleşmeler (Model-Boyut-Kriter-Gösterge ve ilişkili yapılar) ile ilgili tüm servis işlemlerini tanımlar.
// Temel CRUD işlemlerinin yanı sıra, UI için detaylı listeleme ve filtreleme metotlarını da içerir.
// -----------------------------------------------------------------------------


using System.Collections.Generic;
using System.Threading.Tasks;
using ModelAdmin.Application.Dtos.Eslesme;
using AutoMapper;
using ModelAdmin.Domain.Entities;
namespace ModelAdmin.Application.Interfaces;

public interface IEslesmeService
{
    // Sade işlemler (Create/Update için)
    Task<List<EslesmeDto>> GetAllAsync();

    // Belirli bir eşleşmeyi (temel alanlarıyla) ID’ye göre getirir.
    Task<EslesmeDto?> GetByIdAsync(int id);

    // Belirli bir modele ait tüm eşleşmeleri (temel alanlarıyla) getirir.
    Task<List<EslesmeDto>> GetByModelIdAsync(int modelId);

    // Tüm eşleşmeleri detaylı bilgiyle (JOIN’li: model, boyut, kriter adları vs.) birlikte getirir.
    Task<List<EslesmeListDto>> GetAllWithDetailsAsync();

    // Belirli bir eşleşmeyi, detaylı bilgilerle birlikte (JOIN’li) ID’ye göre getirir.
    Task<EslesmeListDto?> GetWithDetailsByIdAsync(int id);

    // Filtre kriterlerine göre (model, kriter, dil vs.) detaylı eşleşme listesini getirir.
    Task<List<EslesmeListDto>> GetFilteredAsync(EslesmeFilterDto filter);

}
