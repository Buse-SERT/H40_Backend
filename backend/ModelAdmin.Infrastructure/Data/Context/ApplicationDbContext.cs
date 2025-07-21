using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using ModelAdmin.Domain.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace ModelAdmin.Infrastructure.Data.Context;

public partial class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Boyutlar> Boyutlar { get; set; }

    public virtual DbSet<Diller> Diller { get; set; }

    public virtual DbSet<Eslesmeler> Eslesmeler { get; set; }

    public virtual DbSet<GostergeCevabinaOneriler> GostergeCevabinaOneriler { get; set; }

    public virtual DbSet<GostergeCevapSablonlari> GostergeCevapSablonlari { get; set; }

    public virtual DbSet<GostergeCevapTurleri> GostergeCevapTurleri { get; set; }

    public virtual DbSet<GostergeCevaplari> GostergeCevaplari { get; set; }

    public virtual DbSet<Gostergeler> Gostergeler { get; set; }

    public virtual DbSet<HastaneModel> HastaneModel { get; set; }

    public virtual DbSet<HastaneModelKullanicilar> HastaneModelKullanicilar { get; set; }

    public virtual DbSet<HastaneTurleri> HastaneTurleri { get; set; }

    public virtual DbSet<Hastaneler> Hastaneler { get; set; }

    public virtual DbSet<KarsilanmaDuzeyi> KarsilanmaDuzeyi { get; set; }

    public virtual DbSet<Kriterler> Kriterler { get; set; }

    public virtual DbSet<KullaniciRol> KullaniciRol { get; set; }

    public virtual DbSet<KullaniciTurleri> KullaniciTurleri { get; set; }

    public virtual DbSet<Kullanicilar> Kullanicilar { get; set; }

    public virtual DbSet<ModelHastaneTuru> ModelHastaneTuru { get; set; }

    public virtual DbSet<ModelKullaniciKapsami> ModelKullaniciKapsami { get; set; }

    public virtual DbSet<ModelSeviye> ModelSeviye { get; set; }

    public virtual DbSet<ModelTurleri> ModelTurleri { get; set; }

    public virtual DbSet<ModelUlke> ModelUlke { get; set; }

    public virtual DbSet<Modeller> Modeller { get; set; }

    public virtual DbSet<RolYetki> RolYetki { get; set; }

    public virtual DbSet<Roller> Roller { get; set; }

    public virtual DbSet<Sehirler> Sehirler { get; set; }

    public virtual DbSet<Seviyeler> Seviyeler { get; set; }

    public virtual DbSet<UlkeDil> UlkeDilleri { get; set; }

    public virtual DbSet<Ulkeler> Ulkeler { get; set; }

    public virtual DbSet<Yetkiler> Yetkiler { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Boyutlar>(entity =>
        {
            entity.HasKey(e => e.BoyutId).HasName("boyutlar_pkey");

            entity.ToTable("boyutlar");

            entity.Property(e => e.BoyutId).HasColumnName("boyut_id");
            entity.Property(e => e.Aktif).HasColumnName("aktif");
            entity.Property(e => e.BoyutAdi)
                .HasMaxLength(255)
                .HasColumnName("boyut_adi");
            entity.Property(e => e.BoyutAllias)
                .HasMaxLength(255)
                .HasColumnName("boyut_allias");
            entity.Property(e => e.BoyutEtiketleri).HasColumnName("boyut_etiketleri");
            entity.Property(e => e.BoyutIdHiyerarsi).HasColumnName("boyut_id_hiyerarsi");
            entity.Property(e => e.DilAdi)
                .HasMaxLength(64)
                .HasColumnName("dil_adi");
            entity.Property(e => e.GuncellemeZamani).HasColumnName("guncelleme_zamani");
            entity.Property(e => e.GuncelleyenKisi)
                .HasMaxLength(64)
                .HasColumnName("guncelleyen_kisi");
            entity.Property(e => e.Hiyerarsi).HasColumnName("hiyerarsi");
            entity.Property(e => e.OlusturanKisi)
                .HasMaxLength(64)
                .HasColumnName("olusturan_kisi");
            entity.Property(e => e.OlusturmaZamani)
                .HasDefaultValueSql("now()")
                .HasColumnName("olusturma_zamani");
            entity.Property(e => e.SilindiMi)
                .HasDefaultValue(false)
                .HasColumnName("silindi_mi");
            entity.Property(e => e.SilinmeTarihi).HasColumnName("silinme_tarihi");
            entity.Property(e => e.UstBoyutId).HasColumnName("ust_boyut_id");

            entity.HasOne(d => d.BoyutIdHiyerarsiNavigation).WithMany(p => p.InverseBoyutIdHiyerarsiNavigation)
                .HasForeignKey(d => d.BoyutIdHiyerarsi)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_boyutlar_boyut_id_hiyerarsi");

            entity.HasOne(d => d.UstBoyut).WithMany(p => p.InverseUstBoyut)
                .HasForeignKey(d => d.UstBoyutId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_boyutlar_ust_boyut_id");
        });

        modelBuilder.Entity<Diller>(entity =>
        {
            entity.HasKey(e => e.DilId).HasName("diller_pkey");

            entity.ToTable("diller");

            entity.Property(e => e.DilId).HasColumnName("dil_id");
            entity.Property(e => e.DilAdi)
                .HasMaxLength(64)
                .HasColumnName("dil_adi");
            entity.Property(e => e.DilKodu)
                .HasMaxLength(16)
                .HasColumnName("dil_kodu");
            entity.Property(e => e.GuncellemeZamani).HasColumnName("guncelleme_zamani");
            entity.Property(e => e.GuncelleyenKisi)
                .HasMaxLength(64)
                .HasColumnName("guncelleyen_kisi");
            entity.Property(e => e.OlusturanKisi)
                .HasMaxLength(64)
                .HasColumnName("olusturan_kisi");
            entity.Property(e => e.OlusturmaZamani)
                .HasDefaultValueSql("now()")
                .HasColumnName("olusturma_zamani");
            entity.Property(e => e.SilindiMi)
                .HasDefaultValue(false)
                .HasColumnName("silindi_mi");
            entity.Property(e => e.SilinmeTarihi).HasColumnName("silinme_tarihi");
        });

        modelBuilder.Entity<Eslesmeler>(entity =>
        {
            entity.HasKey(e => e.EslesmeId).HasName("eslesmeler_pkey");

            entity.ToTable("eslesmeler");

            entity.Property(e => e.EslesmeId).HasColumnName("eslesme_id");
            entity.Property(e => e.Aciklama).HasColumnName("aciklama");
            entity.Property(e => e.Agirligi).HasColumnName("agirligi");
            entity.Property(e => e.Aktif).HasColumnName("aktif");
            entity.Property(e => e.BoyutId).HasColumnName("boyut_id");
            entity.Property(e => e.GostergeCevabinaOnerilerId).HasColumnName("gosterge_cevabina_oneriler_id");
            entity.Property(e => e.GostergeCevapId).HasColumnName("gosterge_cevap_id");
            entity.Property(e => e.GostergeId).HasColumnName("gosterge_id");
            entity.Property(e => e.GosterimSirasi).HasColumnName("gosterim_sirasi");
            entity.Property(e => e.GuncellemeZamani).HasColumnName("guncelleme_zamani");
            entity.Property(e => e.GuncelleyenKisi)
                .HasMaxLength(64)
                .HasColumnName("guncelleyen_kisi");
            entity.Property(e => e.KriterId).HasColumnName("kriter_id");
            entity.Property(e => e.KullaniciTuruId).HasColumnName("kullanici_turu_id");
            entity.Property(e => e.ModelId).HasColumnName("model_id");
            entity.Property(e => e.OlusturanKisi)
                .HasMaxLength(64)
                .HasColumnName("olusturan_kisi");
            entity.Property(e => e.OlusturmaZamani)
                .HasDefaultValueSql("now()")
                .HasColumnName("olusturma_zamani");
            entity.Property(e => e.SeviyeId).HasColumnName("seviye_id");
            entity.Property(e => e.SilindiMi)
                .HasDefaultValue(false)
                .HasColumnName("silindi_mi");
            entity.Property(e => e.SilinmeTarihi).HasColumnName("silinme_tarihi");
            entity.Property(e => e.Turu)
                .HasMaxLength(64)
                .HasColumnName("turu");

            entity.HasOne(d => d.Boyut).WithMany(p => p.Eslesmeler)
                .HasForeignKey(d => d.BoyutId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_eslesmeler_boyutlar_boyut_id");

            entity.HasOne(d => d.GostergeCevabinaOneriler).WithMany(p => p.Eslesmeler)
                .HasForeignKey(d => d.GostergeCevabinaOnerilerId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_eslesmeler_goscvponeri_gosterge_cevabina_oneriler_id");

            entity.HasOne(d => d.GostergeCevap).WithMany(p => p.Eslesmeler)
                .HasForeignKey(d => d.GostergeCevapId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_eslesmeler_goscevap_gosterge_cevap_id");

            entity.HasOne(d => d.Gosterge).WithMany(p => p.Eslesmeler)
                .HasForeignKey(d => d.GostergeId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_eslesmeler_gostergeler_gosterge_id");

            entity.HasOne(d => d.Kriter).WithMany(p => p.Eslesmeler)
                .HasForeignKey(d => d.KriterId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_eslesmeler_kriterler_kriter_id");

            entity.HasOne(d => d.KullaniciTuru).WithMany(p => p.Eslesmeler)
                .HasForeignKey(d => d.KullaniciTuruId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_eslesmeler_kultur_kullanici_turu_id");

            entity.HasOne(d => d.Model).WithMany(p => p.Eslesmeler)
                .HasForeignKey(d => d.ModelId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_eslesmeler_modeller_model_id");

            entity.HasOne(d => d.Seviye).WithMany(p => p.Eslesmeler)
                .HasForeignKey(d => d.SeviyeId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_eslesmeler_seviyeler_seviye_id");
        });

        modelBuilder.Entity<GostergeCevabinaOneriler>(entity =>
        {
            entity.HasKey(e => e.GostergeCevabinaOnerilerId).HasName("gosterge_cevabina_oneriler_pkey");

            entity.ToTable("gosterge_cevabina_oneriler");

            entity.Property(e => e.GostergeCevabinaOnerilerId).HasColumnName("gosterge_cevabina_oneriler_id");
            entity.Property(e => e.DilAdi)
                .HasMaxLength(64)
                .HasColumnName("dil_adi");
            entity.Property(e => e.GostergeCevabinaOneri).HasColumnName("gosterge_cevabina_oneri");
            entity.Property(e => e.GostergeCevapId).HasColumnName("gosterge_cevap_id");
            entity.Property(e => e.GuncellemeZamani).HasColumnName("guncelleme_zamani");
            entity.Property(e => e.GuncelleyenKisi)
                .HasMaxLength(64)
                .HasColumnName("guncelleyen_kisi");
            entity.Property(e => e.KullaniciTuruId).HasColumnName("kullanici_turu_id");
            entity.Property(e => e.OlusturanKisi)
                .HasMaxLength(64)
                .HasColumnName("olusturan_kisi");
            entity.Property(e => e.OlusturmaZamani)
                .HasDefaultValueSql("now()")
                .HasColumnName("olusturma_zamani");
            entity.Property(e => e.SilindiMi)
                .HasDefaultValue(false)
                .HasColumnName("silindi_mi");
            entity.Property(e => e.SilinmeTarihi).HasColumnName("silinme_tarihi");
            entity.Property(e => e.UstGostergeCevabinaOnerilerId).HasColumnName("ust_gosterge_cevabina_oneriler_id");

            entity.HasOne(d => d.GostergeCevap).WithMany(p => p.GostergeCevabinaOneriler)
                .HasForeignKey(d => d.GostergeCevapId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_goscvponeri_goscevap_gosterge_cevap_id");

            entity.HasOne(d => d.KullaniciTuru).WithMany(p => p.GostergeCevabinaOneriler)
                .HasForeignKey(d => d.KullaniciTuruId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_goscvponeri_kultur_kullanici_turu_id");

            entity.HasOne(d => d.UstGostergeCevabinaOneriler).WithMany(p => p.InverseUstGostergeCevabinaOneriler)
                .HasForeignKey(d => d.UstGostergeCevabinaOnerilerId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_goscvponeri_ust_gosterge_cevabina_oneriler_id");
        });

        modelBuilder.Entity<GostergeCevapSablonlari>(entity =>
        {
            entity.HasKey(e => e.GostergeCevapSablonuId).HasName("gosterge_cevap_sablonlari_pkey");

            entity.ToTable("gosterge_cevap_sablonlari");

            entity.Property(e => e.GostergeCevapSablonuId).HasColumnName("gosterge_cevap_sablonu_id");
            entity.Property(e => e.DilAdi)
                .HasMaxLength(64)
                .HasColumnName("dil_adi");
            entity.Property(e => e.GostergeCevapAdi)
                .HasMaxLength(128)
                .HasColumnName("gosterge_cevap_adi");
            entity.Property(e => e.GostergeCevapPuani).HasColumnName("gosterge_cevap_puani");
            entity.Property(e => e.GostergeCevapSablonAdi)
                .HasMaxLength(64)
                .HasColumnName("gosterge_cevap_sablon_adi");
            entity.Property(e => e.GostergeCevapTuruId).HasColumnName("gosterge_cevap_turu_id");
            entity.Property(e => e.GuncellemeZamani).HasColumnName("guncelleme_zamani");
            entity.Property(e => e.GuncelleyenKisi)
                .HasMaxLength(64)
                .HasColumnName("guncelleyen_kisi");
            entity.Property(e => e.OlusturanKisi)
                .HasMaxLength(64)
                .HasColumnName("olusturan_kisi");
            entity.Property(e => e.OlusturmaZamani)
                .HasDefaultValueSql("now()")
                .HasColumnName("olusturma_zamani");
            entity.Property(e => e.SilindiMi)
                .HasDefaultValue(false)
                .HasColumnName("silindi_mi");
            entity.Property(e => e.SilinmeTarihi).HasColumnName("silinme_tarihi");
            entity.Property(e => e.UstGostergeCevapSablonuId).HasColumnName("ust_gosterge_cevap_sablonu_id");

            entity.HasOne(d => d.GostergeCevapTuru).WithMany(p => p.GostergeCevapSablonlari)
                .HasForeignKey(d => d.GostergeCevapTuruId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_goscvpsablon_goscvptur_gosterge_cevap_turu_id");

            entity.HasOne(d => d.UstGostergeCevapSablonu).WithMany(p => p.InverseUstGostergeCevapSablonu)
                .HasForeignKey(d => d.UstGostergeCevapSablonuId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_goscvpsablon_ust_gosterge_cevap_sablonu_id");
        });

        modelBuilder.Entity<GostergeCevapTurleri>(entity =>
        {
            entity.HasKey(e => e.GostergeCevapTuruId).HasName("gosterge_cevap_turleri_pkey");

            entity.ToTable("gosterge_cevap_turleri");

            entity.Property(e => e.GostergeCevapTuruId).HasColumnName("gosterge_cevap_turu_id");
            entity.Property(e => e.GostergeCevapTuru)
                .HasMaxLength(64)
                .HasColumnName("gosterge_cevap_turu");
            entity.Property(e => e.GuncellemeZamani).HasColumnName("guncelleme_zamani");
            entity.Property(e => e.GuncelleyenKisi)
                .HasMaxLength(64)
                .HasColumnName("guncelleyen_kisi");
            entity.Property(e => e.OlusturanKisi)
                .HasMaxLength(64)
                .HasColumnName("olusturan_kisi");
            entity.Property(e => e.OlusturmaZamani)
                .HasDefaultValueSql("now()")
                .HasColumnName("olusturma_zamani");
            entity.Property(e => e.SilindiMi)
                .HasDefaultValue(false)
                .HasColumnName("silindi_mi");
            entity.Property(e => e.SilinmeTarihi).HasColumnName("silinme_tarihi");
        });

        modelBuilder.Entity<GostergeCevaplari>(entity =>
        {
            entity.HasKey(e => e.GostergeCevapId).HasName("gosterge_cevaplari_pkey");

            entity.ToTable("gosterge_cevaplari");

            entity.Property(e => e.GostergeCevapId).HasColumnName("gosterge_cevap_id");
            entity.Property(e => e.Aktif).HasColumnName("aktif");
            entity.Property(e => e.DilAdi)
                .HasMaxLength(50)
                .HasColumnName("dil_adi");
            entity.Property(e => e.GostergeCevapAdi)
                .HasMaxLength(128)
                .HasColumnName("gosterge_cevap_adi");
            entity.Property(e => e.GostergeCevapOnemi)
                .HasMaxLength(32)
                .HasColumnName("gosterge_cevap_onemi");
            entity.Property(e => e.GostergeCevapPuani).HasColumnName("gosterge_cevap_puani");
            entity.Property(e => e.GostergeCevapTuruId).HasColumnName("gosterge_cevap_turu_id");
            entity.Property(e => e.GostergeId).HasColumnName("gosterge_id");
            entity.Property(e => e.GosterimSirasi).HasColumnName("gosterim_sirasi");
            entity.Property(e => e.GuncellemeZamani).HasColumnName("guncelleme_zamani");
            entity.Property(e => e.GuncelleyenKisi)
                .HasMaxLength(64)
                .HasColumnName("guncelleyen_kisi");
            entity.Property(e => e.KullaniciTuruId).HasColumnName("kullanici_turu_id");
            entity.Property(e => e.OlusturanKisi)
                .HasMaxLength(64)
                .HasColumnName("olusturan_kisi");
            entity.Property(e => e.OlusturmaZamani)
                .HasDefaultValueSql("now()")
                .HasColumnName("olusturma_zamani");
            entity.Property(e => e.SilindiMi)
                .HasDefaultValue(false)
                .HasColumnName("silindi_mi");
            entity.Property(e => e.SilinmeTarihi).HasColumnName("silinme_tarihi");
            entity.Property(e => e.UstGostergeCevapId).HasColumnName("ust_gosterge_cevap_id");

            entity.HasOne(d => d.GostergeCevapTuru).WithMany(p => p.GostergeCevaplari)
                .HasForeignKey(d => d.GostergeCevapTuruId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_goscevap_goscvptur_gosterge_cevap_turu_id");

            entity.HasOne(d => d.Gosterge).WithMany(p => p.GostergeCevaplari)
                .HasForeignKey(d => d.GostergeId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("fk_goscevap_gostergeler_gosterge_id");

            entity.HasOne(d => d.KullaniciTuru).WithMany(p => p.GostergeCevaplari)
                .HasForeignKey(d => d.KullaniciTuruId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_goscevap_kultur_kullanici_turu_id");

            entity.HasOne(d => d.UstGostergeCevap).WithMany(p => p.InverseUstGostergeCevap)
                .HasForeignKey(d => d.UstGostergeCevapId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_goscevap_ust_gosterge_cevap_id");
        });

        modelBuilder.Entity<Gostergeler>(entity =>
        {
            entity.HasKey(e => e.GostergeId).HasName("gostergeler_pkey");

            entity.ToTable("gostergeler");

            entity.Property(e => e.GostergeId).HasColumnName("gosterge_id");
            entity.Property(e => e.Aktif).HasColumnName("aktif");
            entity.Property(e => e.DilAdi)
                .HasMaxLength(64)
                .HasColumnName("dil_adi");
            entity.Property(e => e.GostergeAciklamasi).HasColumnName("gosterge_aciklamasi");
            entity.Property(e => e.GostergeAdi).HasColumnName("gosterge_adi");
            entity.Property(e => e.GostergeAllias)
                .HasMaxLength(255)
                .HasColumnName("gosterge_allias");
            entity.Property(e => e.GostergeEtiketleri).HasColumnName("gosterge_etiketleri");
            entity.Property(e => e.GostergeOrnekUygulama).HasColumnName("gosterge_ornek_uygulama");
            entity.Property(e => e.GuncellemeZamani).HasColumnName("guncelleme_zamani");
            entity.Property(e => e.GuncelleyenKisi)
                .HasMaxLength(64)
                .HasColumnName("guncelleyen_kisi");
            entity.Property(e => e.OlusturanKisi)
                .HasMaxLength(64)
                .HasColumnName("olusturan_kisi");
            entity.Property(e => e.OlusturmaZamani)
                .HasDefaultValueSql("now()")
                .HasColumnName("olusturma_zamani");
            entity.Property(e => e.SilindiMi)
                .HasDefaultValue(false)
                .HasColumnName("silindi_mi");
            entity.Property(e => e.SilinmeTarihi).HasColumnName("silinme_tarihi");
            entity.Property(e => e.UstGostergeId).HasColumnName("ust_gosterge_id");

            entity.HasOne(d => d.UstGosterge).WithMany(p => p.InverseUstGosterge)
                .HasForeignKey(d => d.UstGostergeId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_gostergeler_ust_gosterge_id");
        });

        modelBuilder.Entity<HastaneModel>(entity =>
        {
            entity.HasKey(e => e.HastaneModelId).HasName("hastane_model_pkey");

            entity.ToTable("hastane_model");

            entity.Property(e => e.HastaneModelId).HasColumnName("hastane_model_id");
            entity.Property(e => e.Aktif)
                .HasDefaultValue(true)
                .HasColumnName("aktif");
            entity.Property(e => e.AtanmaTarihi).HasColumnName("atanma_tarihi");
            entity.Property(e => e.DilAdi)
                .HasMaxLength(50)
                .HasColumnName("dil_adi");
            entity.Property(e => e.GuncellemeZamani).HasColumnName("guncelleme_zamani");
            entity.Property(e => e.GuncelleyenKisi)
                .HasMaxLength(64)
                .HasColumnName("guncelleyen_kisi");
            entity.Property(e => e.HastaneId).HasColumnName("hastane_id");
            entity.Property(e => e.ModelId).HasColumnName("model_id");
            entity.Property(e => e.OlusturanKisi)
                .HasMaxLength(64)
                .HasColumnName("olusturan_kisi");
            entity.Property(e => e.OlusturmaZamani)
                .HasDefaultValueSql("now()")
                .HasColumnName("olusturma_zamani");
            entity.Property(e => e.SilindiMi)
                .HasDefaultValue(false)
                .HasColumnName("silindi_mi");
            entity.Property(e => e.SilinmeTarihi).HasColumnName("silinme_tarihi");
            entity.Property(e => e.SonGecerlilikTarihi).HasColumnName("son_gecerlilik_tarihi");

            entity.HasOne(d => d.Hastane).WithMany(p => p.HastaneModel)
                .HasForeignKey(d => d.HastaneId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_hasmodel_hastaneler_hastane_id");

            entity.HasOne(d => d.Model).WithMany(p => p.HastaneModel)
                .HasForeignKey(d => d.ModelId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_hasmodel_modtur_model_id");
        });

        modelBuilder.Entity<HastaneModelKullanicilar>(entity =>
        {
            entity.HasKey(e => e.HastaneModelKullaniciId).HasName("hastane_model_kullanicilar_pkey");

            entity.ToTable("hastane_model_kullanicilar");

            entity.Property(e => e.HastaneModelKullaniciId).HasColumnName("hastane_model_kullanici_id");
            entity.Property(e => e.AnketUrl).HasColumnName("anket_url");
            entity.Property(e => e.DelagasyonTarihi).HasColumnName("delagasyon_tarihi");
            entity.Property(e => e.DelegeKullaniciAdi)
                .HasMaxLength(128)
                .HasColumnName("delege_kullanici_adi");
            entity.Property(e => e.DelegeKullaniciEposta)
                .HasMaxLength(64)
                .HasColumnName("delege_kullanici_eposta");
            entity.Property(e => e.GuncellemeZamani).HasColumnName("guncelleme_zamani");
            entity.Property(e => e.GuncelleyenKisi)
                .HasMaxLength(64)
                .HasColumnName("guncelleyen_kisi");
            entity.Property(e => e.HastaneModelId).HasColumnName("hastane_model_id");
            entity.Property(e => e.KayitliKullanici).HasColumnName("kayitli_kullanici");
            entity.Property(e => e.KullaniciId).HasColumnName("kullanici_id");
            entity.Property(e => e.KullaniciTuruId).HasColumnName("kullanici_turu_id");
            entity.Property(e => e.OlusturanKisi)
                .HasMaxLength(64)
                .HasColumnName("olusturan_kisi");
            entity.Property(e => e.OlusturmaZamani)
                .HasDefaultValueSql("now()")
                .HasColumnName("olusturma_zamani");
            entity.Property(e => e.SilindiMi)
                .HasDefaultValue(false)
                .HasColumnName("silindi_mi");
            entity.Property(e => e.SilinmeTarihi).HasColumnName("silinme_tarihi");

            entity.HasOne(d => d.HastaneModel).WithMany(p => p.HastaneModelKullanicilar)
                .HasForeignKey(d => d.HastaneModelId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_hasmodkullanici_hasmodel_hastane_model_id");

            entity.HasOne(d => d.Kullanici).WithMany(p => p.HastaneModelKullanicilar)
                .HasForeignKey(d => d.KullaniciId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_hasmodkullanici_kullanicilar_kullanici_id");

            entity.HasOne(d => d.KullaniciTuru).WithMany(p => p.HastaneModelKullanicilar)
                .HasForeignKey(d => d.KullaniciTuruId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_hasmodkullanici_kultur_kullanici_turu_id");
        });

        modelBuilder.Entity<HastaneTurleri>(entity =>
        {
            entity.HasKey(e => e.HastaneTuruId).HasName("hastane_turleri_pkey");

            entity.ToTable("hastane_turleri");

            entity.Property(e => e.HastaneTuruId).HasColumnName("hastane_turu_id");
            entity.Property(e => e.DilAdi)
                .HasMaxLength(64)
                .HasColumnName("dil_adi");
            entity.Property(e => e.GuncellemeZamani).HasColumnName("guncelleme_zamani");
            entity.Property(e => e.GuncelleyenKisi)
                .HasMaxLength(64)
                .HasColumnName("guncelleyen_kisi");
            entity.Property(e => e.HastaneTuruAdi)
                .HasMaxLength(128)
                .HasColumnName("hastane_turu_adi");
            entity.Property(e => e.OlusturanKisi)
                .HasMaxLength(64)
                .HasColumnName("olusturan_kisi");
            entity.Property(e => e.OlusturmaZamani)
                .HasDefaultValueSql("now()")
                .HasColumnName("olusturma_zamani");
            entity.Property(e => e.SilindiMi)
                .HasDefaultValue(false)
                .HasColumnName("silindi_mi");
            entity.Property(e => e.SilinmeTarihi).HasColumnName("silinme_tarihi");
            entity.Property(e => e.UstHastaneTuruId).HasColumnName("ust_hastane_turu_id");

            entity.HasOne(d => d.UstHastaneTuru).WithMany(p => p.InverseUstHastaneTuru)
                .HasForeignKey(d => d.UstHastaneTuruId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_hastur_ust_hastane_turu_id");
        });

        modelBuilder.Entity<Hastaneler>(entity =>
        {
            entity.HasKey(e => e.HastaneId).HasName("hastaneler_pkey");

            entity.ToTable("hastaneler");

            entity.Property(e => e.HastaneId).HasColumnName("hastane_id");
            entity.Property(e => e.AcilServis).HasColumnName("acil_servis");
            entity.Property(e => e.AcilServisSeviyesi)
                .HasMaxLength(32)
                .HasColumnName("acil_servis_seviyesi");
            entity.Property(e => e.Aktif).HasColumnName("aktif");
            entity.Property(e => e.AyaktanTedavi).HasColumnName("ayaktan_tedavi");
            entity.Property(e => e.GuncellemeZamani).HasColumnName("guncelleme_zamani");
            entity.Property(e => e.GuncelleyenKisi)
                .HasMaxLength(64)
                .HasColumnName("guncelleyen_kisi");
            entity.Property(e => e.HastaneAdi)
                .HasMaxLength(255)
                .HasColumnName("hastane_adi");
            entity.Property(e => e.HastaneEczanesi).HasColumnName("hastane_eczanesi");
            entity.Property(e => e.HastaneTuruId).HasColumnName("hastane_turu_id");
            entity.Property(e => e.KurulusYili).HasColumnName("kurulus_yili");
            entity.Property(e => e.OlusturanKisi)
                .HasMaxLength(64)
                .HasColumnName("olusturan_kisi");
            entity.Property(e => e.OlusturmaZamani)
                .HasDefaultValueSql("now()")
                .HasColumnName("olusturma_zamani");
            entity.Property(e => e.SehirId).HasColumnName("sehir_id");
            entity.Property(e => e.SilindiMi)
                .HasDefaultValue(false)
                .HasColumnName("silindi_mi");
            entity.Property(e => e.SilinmeTarihi).HasColumnName("silinme_tarihi");
            entity.Property(e => e.UlkeId).HasColumnName("ulke_id");
            entity.Property(e => e.YatakSayisi).HasColumnName("yatak_sayisi");
            entity.Property(e => e.YatarakTedavi).HasColumnName("yatarak_tedavi");
            entity.Property(e => e.Ybu).HasColumnName("ybu");
            entity.Property(e => e.YbuSeviyesi)
                .HasMaxLength(32)
                .HasColumnName("ybu_seviyesi");
            entity.Property(e => e.YbuYatakSayisi).HasColumnName("ybu_yatak_sayisi");

            entity.HasOne(d => d.HastaneTuru).WithMany(p => p.Hastaneler)
                .HasForeignKey(d => d.HastaneTuruId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_hastaneler_hastur_hastane_turu_id");

            entity.HasOne(d => d.Sehir).WithMany(p => p.Hastaneler)
                .HasForeignKey(d => d.SehirId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_hastaneler_sehirler_sehir_id");

            entity.HasOne(d => d.Ulke).WithMany(p => p.Hastaneler)
                .HasForeignKey(d => d.UlkeId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_hastaneler_ulkeler_ulke_id");
        });

        modelBuilder.Entity<KarsilanmaDuzeyi>(entity =>
        {
            entity.HasKey(e => e.KarsilanmaDuzeyiId).HasName("karsilanma_duzeyi_pkey");

            entity.ToTable("karsilanma_duzeyi");

            entity.Property(e => e.KarsilanmaDuzeyiId).HasColumnName("karsilanma_duzeyi_id");
            entity.Property(e => e.DilAdi)
                .HasMaxLength(64)
                .HasColumnName("dil_adi");
            entity.Property(e => e.EslesmeId).HasColumnName("eslesme_id");
            entity.Property(e => e.GuncellemeZamani).HasColumnName("guncelleme_zamani");
            entity.Property(e => e.GuncelleyenKisi)
                .HasMaxLength(64)
                .HasColumnName("guncelleyen_kisi");
            entity.Property(e => e.KarsilanmaDuzeyi1)
                .HasMaxLength(64)
                .HasColumnName("karsilanma_duzeyi");
            entity.Property(e => e.MaksimumPuan).HasColumnName("maksimum_puan");
            entity.Property(e => e.MinimumPuan).HasColumnName("minimum_puan");
            entity.Property(e => e.OlusturanKisi)
                .HasMaxLength(64)
                .HasColumnName("olusturan_kisi");
            entity.Property(e => e.OlusturmaZamani)
                .HasDefaultValueSql("now()")
                .HasColumnName("olusturma_zamani");
            entity.Property(e => e.SeviyeId).HasColumnName("seviye_id");
            entity.Property(e => e.SilindiMi)
                .HasDefaultValue(false)
                .HasColumnName("silindi_mi");
            entity.Property(e => e.SilinmeTarihi).HasColumnName("silinme_tarihi");
            entity.Property(e => e.Turu)
                .HasMaxLength(64)
                .HasColumnName("turu");
            entity.Property(e => e.UstKarsilanmaDuzeyiId).HasColumnName("ust_karsilanma_duzeyi_id");

            entity.HasOne(d => d.Eslesme).WithMany(p => p.KarsilanmaDuzeyi)
                .HasForeignKey(d => d.EslesmeId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_karduzeyi_eslesmeler_eslesme_id");

            entity.HasOne(d => d.Seviye).WithMany(p => p.KarsilanmaDuzeyi)
                .HasForeignKey(d => d.SeviyeId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_karduzeyi_seviyeler_seviye_id");

            entity.HasOne(d => d.UstKarsilanmaDuzeyi).WithMany(p => p.InverseUstKarsilanmaDuzeyi)
                .HasForeignKey(d => d.UstKarsilanmaDuzeyiId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_karduzeyi_ust_karsilanma_duzeyi_id");
        }
        );

        modelBuilder.Entity<Kriterler>(entity =>
        {
            entity.HasKey(e => e.KriterId).HasName("kriterler_pkey");

            entity.ToTable("kriterler");

            entity.Property(e => e.KriterId).HasColumnName("kriter_id");
            entity.Property(e => e.Aktif).HasColumnName("aktif");
            entity.Property(e => e.DilAdi)
                .HasMaxLength(64)
                .HasColumnName("dil_adi");
            entity.Property(e => e.GuncellemeZamani).HasColumnName("guncelleme_zamani");
            entity.Property(e => e.GuncelleyenKisi)
                .HasMaxLength(64)
                .HasColumnName("guncelleyen_kisi");
            entity.Property(e => e.KriterAdi).HasColumnName("kriter_adi");
            entity.Property(e => e.KriterAlias)
                .HasMaxLength(128)
                .HasColumnName("kriter_alias");
            entity.Property(e => e.KriterEtiketleri).HasColumnName("kriter_etiketleri");
            entity.Property(e => e.OlusturanKisi)
                .HasMaxLength(64)
                .HasColumnName("olusturan_kisi");
            entity.Property(e => e.OlusturmaZamani)
                .HasDefaultValueSql("now()")
                .HasColumnName("olusturma_zamani");
            entity.Property(e => e.SilindiMi)
                .HasDefaultValue(false)
                .HasColumnName("silindi_mi");
            entity.Property(e => e.SilinmeTarihi).HasColumnName("silinme_tarihi");
            entity.Property(e => e.UstKriterId).HasColumnName("ust_kriter_id");

            entity.HasOne(d => d.UstKriter).WithMany(p => p.InverseUstKriter)
                .HasForeignKey(d => d.UstKriterId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_kriterler_ust_kriter_id");
        });

        modelBuilder.Entity<KullaniciRol>(entity =>
        {
            entity.HasKey(e => e.KullaniciRolId).HasName("kullanici_rol_pkey");

            entity.ToTable("kullanici_rol");

            entity.Property(e => e.KullaniciRolId).HasColumnName("kullanici_rol_id");
            entity.Property(e => e.KullaniciId).HasColumnName("kullanici_id");
            entity.Property(e => e.OlusturanKisi)
                .HasMaxLength(64)
                .HasColumnName("olusturan_kisi");
            entity.Property(e => e.OlusturmaZamani)
                .HasDefaultValueSql("now()")
                .HasColumnName("olusturma_zamani");
            entity.Property(e => e.RolId).HasColumnName("rol_id");

            entity.HasOne(d => d.Kullanici).WithMany(p => p.KullaniciRol)
                .HasForeignKey(d => d.KullaniciId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("fk_kullanicirol_kullanicilar_kullanici_id");

            entity.HasOne(d => d.Rol).WithMany(p => p.KullaniciRol)
                .HasForeignKey(d => d.RolId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("fk_kullanicirol_roller_rol_id");
        });

        modelBuilder.Entity<KullaniciTurleri>(entity =>
        {
            entity.HasKey(e => e.KullaniciTuruId).HasName("kullanici_turleri_pkey");

            entity.ToTable("kullanici_turleri");

            entity.Property(e => e.KullaniciTuruId).HasColumnName("kullanici_turu_id");
            entity.Property(e => e.Aciklama).HasColumnName("aciklama");
            entity.Property(e => e.DilAdi)
                .HasMaxLength(64)
                .HasColumnName("dil_adi");
            entity.Property(e => e.GuncellemeZamani).HasColumnName("guncelleme_zamani");
            entity.Property(e => e.GuncelleyenKisi)
                .HasMaxLength(64)
                .HasColumnName("guncelleyen_kisi");
            entity.Property(e => e.KullaniciTuruAdi)
                .HasMaxLength(64)
                .HasColumnName("kullanici_turu_adi");
            entity.Property(e => e.OlusturanKisi)
                .HasMaxLength(64)
                .HasColumnName("olusturan_kisi");
            entity.Property(e => e.OlusturmaZamani)
                .HasDefaultValueSql("now()")
                .HasColumnName("olusturma_zamani");
            entity.Property(e => e.SilindiMi)
                .HasDefaultValue(false)
                .HasColumnName("silindi_mi");
            entity.Property(e => e.SilinmeTarihi).HasColumnName("silinme_tarihi");
            entity.Property(e => e.UstKullaniciTuruId).HasColumnName("ust_kullanici_turu_id");

            entity.HasOne(d => d.UstKullaniciTuru).WithMany(p => p.InverseUstKullaniciTuru)
                .HasForeignKey(d => d.UstKullaniciTuruId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_kultur_ust_kullanici_turu_id");
        });

        modelBuilder.Entity<Kullanicilar>(entity =>
        {
            entity.HasKey(e => e.KullaniciId).HasName("kullanicilar_pkey");

            entity.ToTable("kullanicilar");

            entity.Property(e => e.KullaniciId).HasColumnName("kullanici_id");
            entity.Property(e => e.ArayuzDilAdi)
                .HasMaxLength(64)
                .HasColumnName("arayuz_dil_adi");
            entity.Property(e => e.DilAdi)
                .HasMaxLength(64)
                .HasColumnName("dil_adi");
            entity.Property(e => e.EPosta)
                .HasMaxLength(64)
                .HasColumnName("e_posta");
            entity.Property(e => e.EPostaDogrulandi).HasColumnName("e_posta_dogrulandi");
            entity.Property(e => e.GuncellemeZamani).HasColumnName("guncelleme_zamani");
            entity.Property(e => e.GuncelleyenKisi)
                .HasMaxLength(64)
                .HasColumnName("guncelleyen_kisi");
            entity.Property(e => e.IrtibatTercihi)
                .HasMaxLength(32)
                .HasColumnName("irtibat_tercihi");
            entity.Property(e => e.KullaniciAdi)
                .HasMaxLength(64)
                .HasColumnName("kullanici_adi");
            entity.Property(e => e.KullaniciSoyadi)
                .HasMaxLength(64)
                .HasColumnName("kullanici_soyadi");
            entity.Property(e => e.KullaniciTuruId).HasColumnName("kullanici_turu_id");
            entity.Property(e => e.MobilTelefon)
                .HasMaxLength(32)
                .HasColumnName("mobil_telefon");
            entity.Property(e => e.OlusturanKisi)
                .HasMaxLength(64)
                .HasColumnName("olusturan_kisi");
            entity.Property(e => e.OlusturmaZamani)
                .HasDefaultValueSql("now()")
                .HasColumnName("olusturma_zamani");
            entity.Property(e => e.Sifre)
                .HasMaxLength(64)
                .HasColumnName("sifre");
            entity.Property(e => e.SilindiMi)
                .HasDefaultValue(false)
                .HasColumnName("silindi_mi");
            entity.Property(e => e.SilinmeTarihi).HasColumnName("silinme_tarihi");
            entity.Property(e => e.UlkeId).HasColumnName("ulke_id");
            entity.Property(e => e.Unvan)
                .HasMaxLength(64)
                .HasColumnName("unvan");

            entity.HasOne(d => d.KullaniciTuru).WithMany(p => p.Kullanicilar)
                .HasForeignKey(d => d.KullaniciTuruId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_kullanicilar_kultur_kullanici_turu_id");

            entity.HasOne(d => d.Ulke).WithMany(p => p.Kullanicilar)
                .HasForeignKey(d => d.UlkeId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_kullanicilar_ulkeler_ulke_id");
        });

        modelBuilder.Entity<ModelHastaneTuru>(entity =>
        {
            entity.HasKey(e => e.ModelHastaneTuruId).HasName("model_hastane_turu_pkey");

            entity.ToTable("model_hastane_turu");

            entity.Property(e => e.ModelHastaneTuruId).HasColumnName("model_hastane_turu_id");
            entity.Property(e => e.GuncellemeZamani).HasColumnName("guncelleme_zamani");
            entity.Property(e => e.GuncelleyenKisi)
                .HasMaxLength(64)
                .HasColumnName("guncelleyen_kisi");
            entity.Property(e => e.HastaneTuruId).HasColumnName("hastane_turu_id");
            entity.Property(e => e.ModelId).HasColumnName("model_id");
            entity.Property(e => e.OlusturanKisi)
                .HasMaxLength(64)
                .HasColumnName("olusturan_kisi");
            entity.Property(e => e.OlusturmaZamani)
                .HasDefaultValueSql("now()")
                .HasColumnName("olusturma_zamani");
            entity.Property(e => e.SilindiMi)
                .HasDefaultValue(false)
                .HasColumnName("silindi_mi");
            entity.Property(e => e.SilinmeTarihi).HasColumnName("silinme_tarihi");

            entity.HasOne(d => d.HastaneTuru).WithMany(p => p.ModelHastaneTuru)
                .HasForeignKey(d => d.HastaneTuruId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_modhastur_hastur_hastane_turu_id");

            entity.HasOne(d => d.Model).WithMany(p => p.ModelHastaneTuru)
                .HasForeignKey(d => d.ModelId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_modhastur_modeller_model_id");
        });

        modelBuilder.Entity<ModelKullaniciKapsami>(entity =>
        {
            entity.HasKey(e => e.ModelKullaniciKapsamiId).HasName("model_kullanici_kapsami_pkey");

            entity.ToTable("model_kullanici_kapsami");

            entity.Property(e => e.ModelKullaniciKapsamiId).HasColumnName("model_kullanici_kapsami_id");
            entity.Property(e => e.GuncellemeZamani).HasColumnName("guncelleme_zamani");
            entity.Property(e => e.GuncelleyenKisi)
                .HasMaxLength(64)
                .HasColumnName("guncelleyen_kisi");
            entity.Property(e => e.KullaniciTuruId).HasColumnName("kullanici_turu_id");
            entity.Property(e => e.ModelId).HasColumnName("model_id");
            entity.Property(e => e.OlusturanKisi)
                .HasMaxLength(64)
                .HasColumnName("olusturan_kisi");
            entity.Property(e => e.OlusturmaZamani)
                .HasDefaultValueSql("now()")
                .HasColumnName("olusturma_zamani");
            entity.Property(e => e.SilindiMi)
                .HasDefaultValue(false)
                .HasColumnName("silindi_mi");
            entity.Property(e => e.SilinmeTarihi).HasColumnName("silinme_tarihi");

            entity.HasOne(d => d.KullaniciTuru).WithMany(p => p.ModelKullaniciKapsami)
                .HasForeignKey(d => d.KullaniciTuruId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_modkulkapsam_kultur_kullanici_turu_id");

            entity.HasOne(d => d.Model).WithMany(p => p.ModelKullaniciKapsami)
                .HasForeignKey(d => d.ModelId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_modkulkapsam_modeller_model_id");
        });

        modelBuilder.Entity<ModelSeviye>(entity =>
        {
            entity.HasKey(e => e.ModelSeviyeId).HasName("model_seviye_pkey");

            entity.ToTable("model_seviye");

            entity.Property(e => e.ModelSeviyeId).HasColumnName("model_seviye_id");
            entity.Property(e => e.GuncellemeZamani).HasColumnName("guncelleme_zamani");
            entity.Property(e => e.GuncelleyenKisi)
                .HasMaxLength(64)
                .HasColumnName("guncelleyen_kisi");
            entity.Property(e => e.ModelId).HasColumnName("model_id");
            entity.Property(e => e.OlusturanKisi)
                .HasMaxLength(64)
                .HasColumnName("olusturan_kisi");
            entity.Property(e => e.OlusturmaZamani)
                .HasDefaultValueSql("now()")
                .HasColumnName("olusturma_zamani");
            entity.Property(e => e.SeviyeId).HasColumnName("seviye_id");
            entity.Property(e => e.SilindiMi)
                .HasDefaultValue(false)
                .HasColumnName("silindi_mi");
            entity.Property(e => e.SilinmeTarihi).HasColumnName("silinme_tarihi");

            entity.HasOne(d => d.Model).WithMany(p => p.ModelSeviye)
                .HasForeignKey(d => d.ModelId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_modseviye_modeller_model_id");

            entity.HasOne(d => d.Seviye).WithMany(p => p.ModelSeviye)
                .HasForeignKey(d => d.SeviyeId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_modseviye_seviyeler_seviye_id");
        });

        modelBuilder.Entity<ModelTurleri>(entity =>
        {
            entity.HasKey(e => e.ModelTuruId).HasName("model_turleri_pkey");

            entity.ToTable("model_turleri");

            entity.Property(e => e.ModelTuruId).HasColumnName("model_turu_id");
            entity.Property(e => e.GuncellemeZamani).HasColumnName("guncelleme_zamani");
            entity.Property(e => e.GuncelleyenKisi)
                .HasMaxLength(64)
                .HasColumnName("guncelleyen_kisi");
            entity.Property(e => e.ModelTuruAdi)
                .HasMaxLength(32)
                .HasColumnName("model_turu_adi");
            entity.Property(e => e.OlusturanKisi)
                .HasMaxLength(64)
                .HasColumnName("olusturan_kisi");
            entity.Property(e => e.OlusturmaZamani)
                .HasDefaultValueSql("now()")
                .HasColumnName("olusturma_zamani");
            entity.Property(e => e.SilindiMi)
                .HasDefaultValue(false)
                .HasColumnName("silindi_mi");
            entity.Property(e => e.SilinmeTarihi).HasColumnName("silinme_tarihi");
        });

        modelBuilder.Entity<ModelUlke>(entity =>
        {
            entity.HasKey(e => e.ModelUlkeId).HasName("model_ulke_pkey");

            entity.ToTable("model_ulke");

            entity.Property(e => e.ModelUlkeId).HasColumnName("model_ulke_id");
            entity.Property(e => e.Aktif).HasColumnName("aktif");
            entity.Property(e => e.DevreyeAlmaTarihi).HasColumnName("devreye_alma_tarihi");
            entity.Property(e => e.DilAdi)
                .HasMaxLength(64)
                .HasColumnName("dil_adi");
            entity.Property(e => e.GuncellemeZamani).HasColumnName("guncelleme_zamani");
            entity.Property(e => e.GuncelleyenKisi)
                .HasMaxLength(64)
                .HasColumnName("guncelleyen_kisi");
            entity.Property(e => e.ModelId).HasColumnName("model_id");
            entity.Property(e => e.OlusturanKisi)
                .HasMaxLength(64)
                .HasColumnName("olusturan_kisi");
            entity.Property(e => e.OlusturmaZamani)
                .HasDefaultValueSql("now()")
                .HasColumnName("olusturma_zamani");
            entity.Property(e => e.SilindiMi)
                .HasDefaultValue(false)
                .HasColumnName("silindi_mi");
            entity.Property(e => e.SilinmeTarihi).HasColumnName("silinme_tarihi");
            entity.Property(e => e.UlkeId).HasColumnName("ulke_id");

            entity.HasOne(d => d.Model).WithMany(p => p.ModelUlke)
                .HasForeignKey(d => d.ModelId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_modulke_modeller_model_id");

            entity.HasOne(d => d.Ulke).WithMany(p => p.ModelUlke)
                .HasForeignKey(d => d.UlkeId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_modulke_ulkeler_ulke_id");
        });

        modelBuilder.Entity<Modeller>(entity =>
        {
            entity.HasKey(e => e.ModelId).HasName("modeller_pkey");

            entity.ToTable("modeller");

            entity.Property(e => e.ModelId).HasColumnName("model_id");
            entity.Property(e => e.Aktif).HasColumnName("aktif");
            entity.Property(e => e.DevredenKaldirilmaTarihi).HasColumnName("devreden_kaldirilma_tarihi");
            entity.Property(e => e.DevreyeAlmaTarihi).HasColumnName("devreye_alma_tarihi");
            entity.Property(e => e.DilAdi)
                .HasMaxLength(64)
                .HasColumnName("dil_adi");
            entity.Property(e => e.GuncellemeZamani).HasColumnName("guncelleme_zamani");
            entity.Property(e => e.GuncelleyenKisi)
                .HasMaxLength(64)
                .HasColumnName("guncelleyen_kisi");
            entity.Property(e => e.KullaniciKapsami)
                .HasMaxLength(32)
                .HasColumnName("kullanici_kapsami");
            entity.Property(e => e.ModelAciklama).HasColumnName("model_aciklama");
            entity.Property(e => e.ModelAliasAdi)
                .HasMaxLength(128)
                .HasColumnName("model_alias_adi");
            entity.Property(e => e.ModelResmiAdi)
                .HasMaxLength(128)
                .HasColumnName("model_resmi_adi");
            entity.Property(e => e.ModelTuruId).HasColumnName("model_turu_id");
            entity.Property(e => e.OlusturanKisi)
                .HasMaxLength(64)
                .HasColumnName("olusturan_kisi");
            entity.Property(e => e.OlusturmaZamani)
                .HasDefaultValueSql("now()")
                .HasColumnName("olusturma_zamani");
            entity.Property(e => e.SilindiMi)
                .HasDefaultValue(false)
                .HasColumnName("silindi_mi");
            entity.Property(e => e.SilinmeTarihi).HasColumnName("silinme_tarihi");
            entity.Property(e => e.UstModelId).HasColumnName("ust_model_id");

            entity.HasOne(d => d.ModelTuru).WithMany(p => p.Modeller)
                .HasForeignKey(d => d.ModelTuruId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_modeller_modtur_model_turu_id");

            entity.HasOne(d => d.UstModel).WithMany(p => p.InverseUstModel)
                .HasForeignKey(d => d.UstModelId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_modeller_ust_model_id");
        });

        modelBuilder.Entity<RolYetki>(entity =>
        {
            entity.HasKey(e => e.RolYetkiId).HasName("rol_yetki_pkey");

            entity.ToTable("rol_yetki");

            entity.Property(e => e.RolYetkiId).HasColumnName("rol_yetki_id");
            entity.Property(e => e.OlusturanKisi)
                .HasMaxLength(64)
                .HasColumnName("olusturan_kisi");
            entity.Property(e => e.OlusturmaZamani)
                .HasDefaultValueSql("now()")
                .HasColumnName("olusturma_zamani");
            entity.Property(e => e.RolId).HasColumnName("rol_id");
            entity.Property(e => e.YetkiId).HasColumnName("yetki_id");

            entity.HasOne(d => d.Rol).WithMany(p => p.RolYetki)
                .HasForeignKey(d => d.RolId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("fk_rolyetki_roller_rol_id");

            entity.HasOne(d => d.Yetki).WithMany(p => p.RolYetki)
                .HasForeignKey(d => d.YetkiId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("fk_rolyetki_yetkiler_yetki_id");
        });

        modelBuilder.Entity<Roller>(entity =>
        {
            entity.HasKey(e => e.RolId).HasName("roller_pkey");

            entity.ToTable("roller");

            entity.Property(e => e.RolId).HasColumnName("rol_id");
            entity.Property(e => e.Aciklama).HasColumnName("aciklama");
            entity.Property(e => e.Aktif).HasColumnName("aktif");
            entity.Property(e => e.GuncellemeZamani).HasColumnName("guncelleme_zamani");
            entity.Property(e => e.GuncelleyenKisi)
                .HasMaxLength(64)
                .HasColumnName("guncelleyen_kisi");
            entity.Property(e => e.OlusturanKisi)
                .HasMaxLength(64)
                .HasColumnName("olusturan_kisi");
            entity.Property(e => e.OlusturmaZamani)
                .HasDefaultValueSql("now()")
                .HasColumnName("olusturma_zamani");
            entity.Property(e => e.RolAdi)
                .HasMaxLength(128)
                .HasColumnName("rol_adi");
            entity.Property(e => e.RolKodu)
                .HasMaxLength(64)
                .HasColumnName("rol_kodu");
            entity.Property(e => e.SilindiMi)
                .HasDefaultValue(false)
                .HasColumnName("silindi_mi");
            entity.Property(e => e.SilinmeTarihi).HasColumnName("silinme_tarihi");
        });

        modelBuilder.Entity<Sehirler>(entity =>
        {
            entity.HasKey(e => e.SehirId).HasName("sehirler_pkey");

            entity.ToTable("sehirler");

            entity.Property(e => e.SehirId).HasColumnName("sehir_id");
            entity.Property(e => e.BolgeAdi)
                .HasMaxLength(64)
                .HasColumnName("bolge_adi");
            entity.Property(e => e.GuncellemeZamani).HasColumnName("guncelleme_zamani");
            entity.Property(e => e.GuncelleyenKisi)
                .HasMaxLength(64)
                .HasColumnName("guncelleyen_kisi");
            entity.Property(e => e.NutsAdi)
                .HasMaxLength(5)
                .HasColumnName("nuts_adi");
            entity.Property(e => e.OlusturanKisi)
                .HasMaxLength(64)
                .HasColumnName("olusturan_kisi");
            entity.Property(e => e.OlusturmaZamani)
                .HasDefaultValueSql("now()")
                .HasColumnName("olusturma_zamani");
            entity.Property(e => e.SehirAdi)
                .HasMaxLength(64)
                .HasColumnName("sehir_adi");
            entity.Property(e => e.SilindiMi)
                .HasDefaultValue(false)
                .HasColumnName("silindi_mi");
            entity.Property(e => e.SilinmeTarihi).HasColumnName("silinme_tarihi");
            entity.Property(e => e.UlkeId).HasColumnName("ulke_id");

            entity.HasOne(d => d.Ulke).WithMany(p => p.Sehirler)
                .HasForeignKey(d => d.UlkeId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_sehirler_ulkeler_ulke_id");
        });

        modelBuilder.Entity<Seviyeler>(entity =>
        {
            entity.HasKey(e => e.SeviyeId).HasName("seviyeler_pkey");

            entity.ToTable("seviyeler");

            entity.Property(e => e.SeviyeId).HasColumnName("seviye_id");
            entity.Property(e => e.DilAdi)
                .HasMaxLength(64)
                .HasColumnName("dil_adi");
            entity.Property(e => e.GuncellemeZamani).HasColumnName("guncelleme_zamani");
            entity.Property(e => e.GuncelleyenKisi)
                .HasMaxLength(64)
                .HasColumnName("guncelleyen_kisi");
            entity.Property(e => e.OlusturanKisi)
                .HasMaxLength(64)
                .HasColumnName("olusturan_kisi");
            entity.Property(e => e.OlusturmaZamani)
                .HasDefaultValueSql("now()")
                .HasColumnName("olusturma_zamani");
            entity.Property(e => e.SeviyeAdi)
                .HasMaxLength(32)
                .HasColumnName("seviye_adi");
            entity.Property(e => e.SilindiMi)
                .HasDefaultValue(false)
                .HasColumnName("silindi_mi");
            entity.Property(e => e.SilinmeTarihi).HasColumnName("silinme_tarihi");
            entity.Property(e => e.UstSeviyeId).HasColumnName("ust_seviye_id");

            entity.HasOne(d => d.UstSeviye).WithMany(p => p.InverseUstSeviye)
                .HasForeignKey(d => d.UstSeviyeId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_seviyeler_ust_seviye_id");
        });

        modelBuilder.Entity<UlkeDil>(entity =>
        {
            entity.HasKey(e => e.UlkeDilId).HasName("ulke_dil_pkey");

            entity.ToTable("ulke_dil");

            entity.Property(e => e.UlkeDilId).HasColumnName("ulke_dil_id");
            entity.Property(e => e.DilId).HasColumnName("dil_id");
            entity.Property(e => e.GuncellemeZamani).HasColumnName("guncelleme_zamani");
            entity.Property(e => e.GuncelleyenKisi)
                .HasMaxLength(64)
                .HasColumnName("guncelleyen_kisi");
            entity.Property(e => e.OlusturanKisi)
                .HasMaxLength(64)
                .HasColumnName("olusturan_kisi");
            entity.Property(e => e.OlusturmaZamani)
                .HasDefaultValueSql("now()")
                .HasColumnName("olusturma_zamani");
            entity.Property(e => e.SilindiMi)
                .HasDefaultValue(false)
                .HasColumnName("silindi_mi");
            entity.Property(e => e.SilinmeTarihi).HasColumnName("silinme_tarihi");
            entity.Property(e => e.UlkeId).HasColumnName("ulke_id");
            entity.Property(e => e.Varsayilan).HasColumnName("varsayilan");

            entity.HasOne(d => d.Dil).WithMany(p => p.UlkeDil)
                .HasForeignKey(d => d.DilId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_ulkedil_diller_dil_id");

            entity.HasOne(d => d.Ulke).WithMany(p => p.UlkeDil)
                .HasForeignKey(d => d.UlkeId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_ulkedil_ulkeler_ulke_id");
        });

        modelBuilder.Entity<Ulkeler>(entity =>
        {
            entity.HasKey(e => e.UlkeId).HasName("ulkeler_pkey");

            entity.ToTable("ulkeler");

            entity.Property(e => e.UlkeId).HasColumnName("ulke_id");
            entity.Property(e => e.GuncellemeZamani).HasColumnName("guncelleme_zamani");
            entity.Property(e => e.GuncelleyenKisi)
                .HasMaxLength(64)
                .HasColumnName("guncelleyen_kisi");
            entity.Property(e => e.OlusturanKisi)
                .HasMaxLength(64)
                .HasColumnName("olusturan_kisi");
            entity.Property(e => e.OlusturmaZamani)
                .HasDefaultValueSql("now()")
                .HasColumnName("olusturma_zamani");
            entity.Property(e => e.SilindiMi)
                .HasDefaultValue(false)
                .HasColumnName("silindi_mi");
            entity.Property(e => e.SilinmeTarihi).HasColumnName("silinme_tarihi");
            entity.Property(e => e.UlkeAdi)
                .HasMaxLength(64)
                .HasColumnName("ulke_adi");
            entity.Property(e => e.UlkeKodu)
                .HasMaxLength(8)
                .HasColumnName("ulke_kodu");
        });

        modelBuilder.Entity<Yetkiler>(entity =>
        {
            entity.HasKey(e => e.YetkiId).HasName("yetkiler_pkey");

            entity.ToTable("yetkiler");

            entity.HasIndex(e => e.YetkiKodu, "yetkiler_yetki_kodu_key").IsUnique();

            entity.Property(e => e.YetkiId).HasColumnName("yetki_id");
            entity.Property(e => e.GuncellemeZamani).HasColumnName("guncelleme_zamani");
            entity.Property(e => e.GuncelleyenKisi)
                .HasMaxLength(64)
                .HasColumnName("guncelleyen_kisi");
            entity.Property(e => e.Kategori)
                .HasMaxLength(128)
                .HasColumnName("kategori");
            entity.Property(e => e.OlusturanKisi)
                .HasMaxLength(64)
                .HasColumnName("olusturan_kisi");
            entity.Property(e => e.OlusturmaZamani)
                .HasDefaultValueSql("now()")
                .HasColumnName("olusturma_zamani");
            entity.Property(e => e.SilindiMi)
                .HasDefaultValue(false)
                .HasColumnName("silindi_mi");
            entity.Property(e => e.SilinmeTarihi).HasColumnName("silinme_tarihi");
            entity.Property(e => e.YetkiAdi)
                .HasMaxLength(255)
                .HasColumnName("yetki_adi");
            entity.Property(e => e.YetkiKodu)
                .HasMaxLength(128)
                .HasColumnName("yetki_kodu");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
