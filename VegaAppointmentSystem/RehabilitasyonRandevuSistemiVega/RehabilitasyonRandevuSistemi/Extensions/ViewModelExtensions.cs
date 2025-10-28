using RehabilitasyonRandevuSistemi.Models;
using RehabilitasyonRandevuSistemi.Models.ViewModels;
using RehabilitasyonRandevuSistemi.Models.Enums;

namespace RehabilitasyonRandevuSistemi.Extensions;

/// <summary>
/// 🔄 ViewModel-Model dönüşümleri için extension methods
/// </summary>
public static class ViewModelExtensions
{
    /// <summary>
    /// RandevuViewModel'i Randevu modeline çevirir
    /// </summary>
    public static Randevu ToModel(this RandevuViewModel viewModel)
    {
        return new Randevu
        {
            Id = viewModel.Id.GetValueOrDefault(),
            DanisanId = viewModel.DanisanId,
            TerapistId = viewModel.TerapistId,
            UzmanlikAlaniKategorisiId = viewModel.UzmanlikAlaniKategorisiId,
            Baslangic = viewModel.Baslangic,
            Bitis = viewModel.Bitis,
            Ucret = viewModel.Ucret,
            Not = viewModel.Not,
            OdemeAlindi = viewModel.OdemeAlindi,
            IptalNedeni = viewModel.IptalNedeni,
            RandevuDurumu = viewModel.RandevuDurumu,
            GrupSeansiMi = viewModel.GrupSeansiMi,
            MaksimumKatilimci = viewModel.MaksimumKatilimci,
            AktifMi = true
        };
    }

    /// <summary>
    /// Randevu modelini RandevuViewModel'e çevirir
    /// </summary>
    public static RandevuViewModel ToViewModel(this Randevu model)
    {
        return new RandevuViewModel
        {
            Id = model.Id,
            DanisanId = model.DanisanId ?? 0,
            TerapistId = model.TerapistId,
            UzmanlikAlaniKategorisiId = model.UzmanlikAlaniKategorisiId ?? 0,
            Baslangic = model.Baslangic,
            Bitis = model.Bitis,
            Ucret = model.Ucret,
            Not = model.Not,
            OdemeAlindi = model.OdemeAlindi,
            IptalNedeni = model.IptalNedeni,
            RandevuDurumu = model.RandevuDurumu,
            GrupSeansiMi = model.GrupSeansiMi,
            MaksimumKatilimci = model.MaksimumKatilimci,
            DanisanAdi = model.Danisan?.AdSoyad,
            TerapistAdi = model.Terapist?.AdSoyad,
            UzmanlikAlaniAdi = model.UzmanlikAlaniKategorisi?.Ad
        };
    }

    /// <summary>
    /// EvOdeviViewModel'i EvOdevi modeline çevirir
    /// </summary>
    public static EvOdevi ToModel(this EvOdeviViewModel viewModel)
    {
        return new EvOdevi
        {
            Id = viewModel.Id,
            TerapistId = viewModel.TerapistId,
            DanisanId = viewModel.DanisanId,
            SeansNotuId = viewModel.SeansNotuId,
            Baslik = viewModel.Baslik,
            Aciklama = viewModel.Aciklama,
            VerilisTarihi = viewModel.VerilisTarihi,
            TeslimTarihi = viewModel.TeslimTarihi,
            Durum = viewModel.Durum,
            TerapistNotu = viewModel.TerapistNotu,
            Degerlendirme = viewModel.Degerlendirme,
            AktifMi = true
        };
    }

    /// <summary>
    /// EvOdevi modelini EvOdeviViewModel'e çevirir
    /// </summary>
    public static EvOdeviViewModel ToViewModel(this EvOdevi model)
    {
        return new EvOdeviViewModel
        {
            Id = model.Id,
            TerapistId = model.TerapistId,
            DanisanId = model.DanisanId,
            SeansNotuId = model.SeansNotuId,
            Baslik = model.Baslik,
            Aciklama = model.Aciklama,
            VerilisTarihi = model.VerilisTarihi,
            TeslimTarihi = model.TeslimTarihi,
            Durum = model.Durum,
            TerapistNotu = model.TerapistNotu,
            Degerlendirme = model.Degerlendirme,
            TerapistAdi = model.Terapist?.AdSoyad ?? string.Empty,
            DanisanAdi = model.Danisan?.AdSoyad ?? string.Empty
        };
    }

    /// <summary>
    /// OdemeViewModel'i Odeme modeline çevirir
    /// </summary>
    public static Odeme ToModel(this OdemeViewModel viewModel)
    {
        return new Odeme
        {
            Id = viewModel.Id.GetValueOrDefault(),
            DanisanId = viewModel.DanisanId,
            RandevuId = viewModel.RandevuId,
            Tutar = viewModel.Tutar,
            Tarih = viewModel.Tarih,
            Aciklama = viewModel.Aciklama,
            AktifMi = true
        };
    }

    /// <summary>
    /// Odeme modelini OdemeViewModel'e çevirir
    /// </summary>
    public static OdemeViewModel ToViewModel(this Odeme model)
    {
        return new OdemeViewModel
        {
            Id = model.Id,
            DanisanId = model.DanisanId,
            RandevuId = model.RandevuId,
            Tutar = model.Tutar,
            Tarih = model.Tarih,
            Aciklama = model.Aciklama ?? string.Empty,
            DanisanAdSoyad = model.Danisan?.AdSoyad ?? string.Empty
        };
    }
}
