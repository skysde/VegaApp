using AutoMapper;
using RehabilitasyonRandevuSistemi.Models;
using RehabilitasyonRandevuSistemi.Models.ViewModels;
using RehabilitasyonRandevuSistemi.Models.Enums;
using RehabilitasyonRandevuSistemi.Extensions;

namespace RehabilitasyonRandevuSistemi.Mapping;

/// <summary>
/// 🗺️ AutoMapper konfigürasyonu - Model ve ViewModel arası mapping
/// </summary>
public class AutoMapperProfile : Profile
{
    public AutoMapperProfile()
    {
        // Randevu mapping'leri
        CreateMap<Randevu, RandevuViewModel>()
            .ForMember(dest => dest.DanisanAdSoyad, opt => opt.MapFrom(src => src.Danisan != null ? src.Danisan.AdSoyad : ""))
            .ForMember(dest => dest.TerapistAdi, opt => opt.MapFrom(src => src.Terapist != null ? src.Terapist.AdSoyad : ""))
            .ForMember(dest => dest.UzmanlikAlaniAdi, opt => opt.MapFrom(src => src.UzmanlikAlaniKategorisi != null ? src.UzmanlikAlaniKategorisi.Ad : ""))
            .ForMember(dest => dest.RandevuDurumuAdi, opt => opt.MapFrom(src => src.RandevuDurumu.GetDisplayName()))
            .ForMember(dest => dest.RandevuDurumuRenk, opt => opt.MapFrom(src => src.RandevuDurumu.GetDefaultColorCode()));

        CreateMap<RandevuViewModel, Randevu>();

        // Danışan mapping'leri - Detaylı mapping konfigürasyonu
        CreateMap<Danisan, DanisanViewModel>()
            .ForMember(dest => dest.Yas, opt => opt.MapFrom(src => src.DogumTarihi != default ? 
                DateTime.Now.Year - src.DogumTarihi.Year - 
                (DateTime.Now.Month < src.DogumTarihi.Month || 
                 (DateTime.Now.Month == src.DogumTarihi.Month && DateTime.Now.Day < src.DogumTarihi.Day) ? 1 : 0) : 0))
            .ForMember(dest => dest.AyrilmaNedeni, opt => opt.MapFrom(src => src.AyrilmaNedeniKategorisi != null ? src.AyrilmaNedeniKategorisi.ToString() : null))
            .ForMember(dest => dest.RowVersion, opt => opt.MapFrom(src => src.RowVersion ?? Array.Empty<byte>()));

        CreateMap<DanisanViewModel, Danisan>()
            .ForMember(dest => dest.Randevular, opt => opt.Ignore())
            .ForMember(dest => dest.Odemeler, opt => opt.Ignore())
            .ForMember(dest => dest.SeansNotlari, opt => opt.Ignore())
            .ForMember(dest => dest.GrupKatilimlari, opt => opt.Ignore())
            .ForMember(dest => dest.AileToplantilari, opt => opt.Ignore())
            .ForMember(dest => dest.GelisimRaporlari, opt => opt.Ignore())
            .ForMember(dest => dest.Devamsizliklar, opt => opt.Ignore())
            .ForMember(dest => dest.EvOdevleri, opt => opt.Ignore())
            .ForMember(dest => dest.DoktorRaporlari, opt => opt.Ignore())
            .ForMember(dest => dest.DanisanDoktorlar, opt => opt.Ignore())
            .ForMember(dest => dest.AyrilmaNedeniKategorisi, opt => opt.Ignore())
            .ForMember(dest => dest.RowVersion, opt => opt.MapFrom(src => src.RowVersion ?? Array.Empty<byte>()));

        // Terapist mapping'leri
        CreateMap<Terapist, TerapistViewModel>();
        CreateMap<TerapistViewModel, Terapist>();

        // Personel mapping'leri
        CreateMap<Personel, PersonelViewModel>()
            .ForMember(dest => dest.Cinsiyet, opt => opt.MapFrom(src => src.Cinsiyet.ToString()));
        
        CreateMap<PersonelViewModel, Personel>()
            .ForMember(dest => dest.Cinsiyet, opt => opt.MapFrom(src => 
                Enum.Parse<Cinsiyet>(src.Cinsiyet ?? "Belirtilmemis", true)))
            .ForMember(dest => dest.Maaslar, opt => opt.Ignore())
            .ForMember(dest => dest.Izinler, opt => opt.Ignore())
            .ForMember(dest => dest.Devamsizliklar, opt => opt.Ignore());

        // Ödeme mapping'leri
        CreateMap<Odeme, OdemeViewModel>()
            .ForMember(dest => dest.DanisanAdSoyad, opt => opt.MapFrom(src => src.Danisan != null ? src.Danisan.AdSoyad : ""));

        CreateMap<OdemeViewModel, Odeme>();

        // SeansTipi mapping'leri kaldırıldı - artık Terapist.UzmanlikAlani kullanılıyor


        // Kullanıcı mapping'leri
        CreateMap<Kullanici, KullaniciViewModel>();
        CreateMap<KullaniciViewModel, Kullanici>();

        // Rol mapping'leri
        CreateMap<Rol, RolViewModel>();
        CreateMap<RolViewModel, Rol>();

        // Seans Notu mapping'leri
        CreateMap<SeansNotu, SeansNotuViewModel>();
        CreateMap<SeansNotuViewModel, SeansNotu>();

        // 📊 Dashboard Mapping
        CreateMap<DashboardViewModel, DashboardViewModel>()
            .ReverseMap();

        // 📊 Rapor Mapping'leri
        CreateMap<RandevuRaporViewModel, RandevuRaporViewModel>()
            .ReverseMap();

        CreateMap<DanisanRaporViewModel, DanisanRaporViewModel>()
            .ReverseMap();

        CreateMap<OdemeAnalizViewModel, OdemeAnalizViewModel>()
            .ReverseMap();

        CreateMap<GenelRaporViewModel, GenelRaporViewModel>()
            .ReverseMap();
    }
} 