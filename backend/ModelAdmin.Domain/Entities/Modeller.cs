using System;
using System.Collections.Generic;

namespace ModelAdmin.Domain.Entities;

public partial class Modeller
{
    public int ModelId { get; set; }

    public int? UstModelId { get; set; }

    public int? ModelTuruId { get; set; }

    public string? ModelResmiAdi { get; set; }

    public string? ModelAliasAdi { get; set; }

    public string? ModelAciklama { get; set; }

    public string? KullaniciKapsami { get; set; }

    public short? Aktif { get; set; }

    public DateTime? DevreyeAlmaTarihi { get; set; }

    public DateTime? DevredenKaldirilmaTarihi { get; set; }

    public string? DilAdi { get; set; }

    public DateTime OlusturmaZamani { get; set; }

    public string? OlusturanKisi { get; set; }

    public DateTime? GuncellemeZamani { get; set; }

    public string? GuncelleyenKisi { get; set; }

    public bool SilindiMi { get; set; }

    public DateTime? SilinmeTarihi { get; set; }

    public virtual ICollection<Eslesmeler> Eslesmeler { get; set; } = new List<Eslesmeler>();

    public virtual ICollection<HastaneModel> HastaneModel { get; set; } = new List<HastaneModel>();

    public virtual ICollection<Modeller> InverseUstModel { get; set; } = new List<Modeller>();

    public virtual ICollection<ModelHastaneTuru> ModelHastaneTuru { get; set; } = new List<ModelHastaneTuru>();

    public virtual ICollection<ModelKullaniciKapsami> ModelKullaniciKapsami { get; set; } = new List<ModelKullaniciKapsami>();

    public virtual ICollection<ModelSeviye> ModelSeviye { get; set; } = new List<ModelSeviye>();

    public virtual ModelTurleri? ModelTuru { get; set; }

    public virtual ICollection<ModelUlke> ModelUlke { get; set; } = new List<ModelUlke>();

    public virtual Modeller? UstModel { get; set; }
}
