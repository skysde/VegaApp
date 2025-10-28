using RehabilitasyonRandevuSistemi.Models.Enums;

namespace RehabilitasyonRandevuSistemi.Services;

/// <summary>
/// 📊 Duyusal İşlem Test Skor Hesaplama Servisi
/// 3-10 yaş duyusal işlem testi için skor kategorilerini hesaplar
/// </summary>
public static class DuyusalIslemTestSkorHesaplama
{
    /// <summary>
    /// Skorun hangi kategoriye ait olduğunu hesaplar
    /// </summary>
    /// <param name="kategori">Test kategorisi</param>
    /// <param name="skor">Girilen skor</param>
    /// <returns>Kategori</returns>
    public static DuyusalIslemKategori SkorKategorisiniHesapla(string kategori, int skor)
    {
        return kategori switch
        {
            // MODÜLASYON Kategorileri
            "DuyusalGirdiArama" => skor switch
            {
                >= 82 and <= 85 => DuyusalIslemKategori.MuhtemelFarkAz,
                >= 63 and <= 81 => DuyusalIslemKategori.TipikPerformans,
                >= 55 and <= 62 => DuyusalIslemKategori.MuhtemelFarkFazla,
                >= 17 and <= 54 => DuyusalIslemKategori.KesinFarkFazla,
                _ => DuyusalIslemKategori.KesinFarkAz
            },

            "DuygusalTepki" => skor switch
            {
                >= 75 and <= 80 => DuyusalIslemKategori.MuhtemelFarkAz,
                >= 57 and <= 74 => DuyusalIslemKategori.TipikPerformans,
                >= 48 and <= 56 => DuyusalIslemKategori.MuhtemelFarkFazla,
                >= 16 and <= 47 => DuyusalIslemKategori.KesinFarkFazla,
                _ => DuyusalIslemKategori.KesinFarkAz
            },

            "DusukEnduransTonus" => skor switch
            {
                >= 39 and <= 45 => DuyusalIslemKategori.TipikPerformans,
                >= 36 and <= 38 => DuyusalIslemKategori.MuhtemelFarkFazla,
                >= 9 and <= 35 => DuyusalIslemKategori.KesinFarkFazla,
                _ => DuyusalIslemKategori.KesinFarkAz
            },

            "OralDuyusalHassasiyet" => skor switch
            {
                >= 45 => DuyusalIslemKategori.MuhtemelFarkAz,
                >= 33 and <= 44 => DuyusalIslemKategori.TipikPerformans,
                >= 27 and <= 32 => DuyusalIslemKategori.MuhtemelFarkFazla,
                >= 9 and <= 26 => DuyusalIslemKategori.KesinFarkFazla,
                _ => DuyusalIslemKategori.KesinFarkAz
            },

            "DikkatsizlikDagınıklık" => skor switch
            {
                >= 33 and <= 35 => DuyusalIslemKategori.MuhtemelFarkAz,
                >= 25 and <= 32 => DuyusalIslemKategori.TipikPerformans,
                >= 22 and <= 24 => DuyusalIslemKategori.MuhtemelFarkFazla,
                >= 7 and <= 21 => DuyusalIslemKategori.KesinFarkFazla,
                _ => DuyusalIslemKategori.KesinFarkAz
            },

            "ZayifKayit" => skor switch
            {
                >= 33 and <= 40 => DuyusalIslemKategori.TipikPerformans,
                >= 30 and <= 32 => DuyusalIslemKategori.MuhtemelFarkFazla,
                >= 8 and <= 29 => DuyusalIslemKategori.KesinFarkFazla,
                _ => DuyusalIslemKategori.KesinFarkAz
            },

            "DuyuHassasiyeti" => skor switch
            {
                >= 16 and <= 20 => DuyusalIslemKategori.TipikPerformans,
                >= 14 and <= 15 => DuyusalIslemKategori.MuhtemelFarkFazla,
                >= 4 and <= 13 => DuyusalIslemKategori.KesinFarkFazla,
                _ => DuyusalIslemKategori.KesinFarkAz
            },

            "Hareketsiz" => skor switch
            {
                >= 18 and <= 20 => DuyusalIslemKategori.MuhtemelFarkAz,
                >= 12 and <= 17 => DuyusalIslemKategori.TipikPerformans,
                >= 10 and <= 11 => DuyusalIslemKategori.MuhtemelFarkFazla,
                >= 4 and <= 9 => DuyusalIslemKategori.KesinFarkFazla,
                _ => DuyusalIslemKategori.KesinFarkAz
            },

            "AlgisalInceMotor" => skor switch
            {
                >= 10 and <= 15 => DuyusalIslemKategori.TipikPerformans,
                >= 8 and <= 9 => DuyusalIslemKategori.MuhtemelFarkFazla,
                >= 3 and <= 7 => DuyusalIslemKategori.KesinFarkFazla,
                _ => DuyusalIslemKategori.KesinFarkAz
            },

            // DAVRANIŞSAL VE DUYGUSAL CEVAPLAR
            "Kayit" => skor switch
            {
                >= 73 and <= 75 => DuyusalIslemKategori.MuhtemelFarkAz,
                >= 64 and <= 72 => DuyusalIslemKategori.TipikPerformans,
                >= 59 and <= 63 => DuyusalIslemKategori.MuhtemelFarkFazla,
                >= 15 and <= 58 => DuyusalIslemKategori.KesinFarkFazla,
                _ => DuyusalIslemKategori.KesinFarkAz
            },

            "Arayis" => skor switch
            {
                >= 124 and <= 130 => DuyusalIslemKategori.MuhtemelFarkAz,
                >= 103 and <= 123 => DuyusalIslemKategori.TipikPerformans,
                >= 92 and <= 102 => DuyusalIslemKategori.MuhtemelFarkFazla,
                >= 26 and <= 91 => DuyusalIslemKategori.KesinFarkFazla,
                _ => DuyusalIslemKategori.KesinFarkAz
            },

            "Hassasiyet" => skor switch
            {
                >= 95 and <= 100 => DuyusalIslemKategori.MuhtemelFarkAz,
                >= 81 and <= 94 => DuyusalIslemKategori.TipikPerformans,
                >= 73 and <= 80 => DuyusalIslemKategori.MuhtemelFarkFazla,
                >= 20 and <= 72 => DuyusalIslemKategori.KesinFarkFazla,
                _ => DuyusalIslemKategori.KesinFarkAz
            },

            "Kacinma" => skor switch
            {
                >= 141 and <= 145 => DuyusalIslemKategori.KesinFarkAz,
                >= 134 and <= 140 => DuyusalIslemKategori.MuhtemelFarkAz,
                >= 113 and <= 133 => DuyusalIslemKategori.TipikPerformans,
                >= 103 and <= 112 => DuyusalIslemKategori.MuhtemelFarkFazla,
                >= 29 and <= 102 => DuyusalIslemKategori.KesinFarkFazla,
                _ => DuyusalIslemKategori.KesinFarkAz
            },

            // DUYUSAL İŞLEM Kategorileri
            "DuymaIslemi" => skor switch
            {
                >= 39 and <= 40 => DuyusalIslemKategori.MuhtemelFarkAz,
                >= 30 and <= 38 => DuyusalIslemKategori.TipikPerformans,
                >= 26 and <= 29 => DuyusalIslemKategori.MuhtemelFarkFazla,
                >= 8 and <= 25 => DuyusalIslemKategori.KesinFarkFazla,
                _ => DuyusalIslemKategori.KesinFarkAz
            },

            "GormeIslemi" => skor switch
            {
                >= 44 and <= 45 => DuyusalIslemKategori.MuhtemelFarkAz,
                >= 34 and <= 43 => DuyusalIslemKategori.TipikPerformans,
                >= 29 and <= 33 => DuyusalIslemKategori.MuhtemelFarkFazla,
                >= 9 and <= 28 => DuyusalIslemKategori.KesinFarkFazla,
                _ => DuyusalIslemKategori.KesinFarkAz
            },

            "VestibulerIslem" => skor switch
            {
                >= 54 and <= 55 => DuyusalIslemKategori.MuhtemelFarkAz,
                >= 42 and <= 53 => DuyusalIslemKategori.TipikPerformans,
                >= 36 and <= 41 => DuyusalIslemKategori.MuhtemelFarkFazla,
                >= 11 and <= 35 => DuyusalIslemKategori.KesinFarkFazla,
                _ => DuyusalIslemKategori.KesinFarkAz
            },

            "DokunmaIslem" => skor switch
            {
                >= 89 and <= 90 => DuyusalIslemKategori.MuhtemelFarkAz,
                >= 69 and <= 88 => DuyusalIslemKategori.TipikPerformans,
                >= 59 and <= 68 => DuyusalIslemKategori.MuhtemelFarkFazla,
                >= 18 and <= 58 => DuyusalIslemKategori.KesinFarkFazla,
                _ => DuyusalIslemKategori.KesinFarkAz
            },

            "CokluDuyusalIslem" => skor switch
            {
                >= 34 and <= 35 => DuyusalIslemKategori.MuhtemelFarkAz,
                >= 26 and <= 33 => DuyusalIslemKategori.TipikPerformans,
                >= 22 and <= 25 => DuyusalIslemKategori.MuhtemelFarkFazla,
                >= 7 and <= 21 => DuyusalIslemKategori.KesinFarkFazla,
                _ => DuyusalIslemKategori.KesinFarkAz
            },

            "OralDuyusalIslem" => skor switch
            {
                >= 59 and <= 60 => DuyusalIslemKategori.MuhtemelFarkAz,
                >= 45 and <= 58 => DuyusalIslemKategori.TipikPerformans,
                >= 38 and <= 44 => DuyusalIslemKategori.MuhtemelFarkFazla,
                >= 12 and <= 37 => DuyusalIslemKategori.KesinFarkFazla,
                _ => DuyusalIslemKategori.KesinFarkAz
            },

            "EnduransTonus" => skor switch
            {
                >= 44 and <= 45 => DuyusalIslemKategori.MuhtemelFarkAz,
                >= 34 and <= 43 => DuyusalIslemKategori.TipikPerformans,
                >= 29 and <= 33 => DuyusalIslemKategori.MuhtemelFarkFazla,
                >= 9 and <= 28 => DuyusalIslemKategori.KesinFarkFazla,
                _ => DuyusalIslemKategori.KesinFarkAz
            },

            "HareketVucutPozisyonu" => skor switch
            {
                >= 49 and <= 50 => DuyusalIslemKategori.MuhtemelFarkAz,
                >= 38 and <= 48 => DuyusalIslemKategori.TipikPerformans,
                >= 32 and <= 37 => DuyusalIslemKategori.MuhtemelFarkFazla,
                >= 10 and <= 31 => DuyusalIslemKategori.KesinFarkFazla,
                _ => DuyusalIslemKategori.KesinFarkAz
            },

            "AktiviteSeviyesi" => skor switch
            {
                >= 34 and <= 35 => DuyusalIslemKategori.MuhtemelFarkAz,
                >= 26 and <= 33 => DuyusalIslemKategori.TipikPerformans,
                >= 22 and <= 25 => DuyusalIslemKategori.MuhtemelFarkFazla,
                >= 7 and <= 21 => DuyusalIslemKategori.KesinFarkFazla,
                _ => DuyusalIslemKategori.KesinFarkAz
            },

            "DuyusalGirdiDuzenleme" => skor switch
            {
                >= 19 and <= 20 => DuyusalIslemKategori.MuhtemelFarkAz,
                >= 15 and <= 18 => DuyusalIslemKategori.TipikPerformans,
                >= 13 and <= 14 => DuyusalIslemKategori.MuhtemelFarkFazla,
                >= 4 and <= 12 => DuyusalIslemKategori.KesinFarkFazla,
                _ => DuyusalIslemKategori.KesinFarkAz
            },

            "GorselGirdiDuzenleme" => skor switch
            {
                >= 19 and <= 20 => DuyusalIslemKategori.MuhtemelFarkAz,
                >= 15 and <= 18 => DuyusalIslemKategori.TipikPerformans,
                >= 13 and <= 14 => DuyusalIslemKategori.MuhtemelFarkFazla,
                >= 4 and <= 12 => DuyusalIslemKategori.KesinFarkFazla,
                _ => DuyusalIslemKategori.KesinFarkAz
            },

            "DuygusalSosyalCevaplar" => skor switch
            {
                >= 84 and <= 85 => DuyusalIslemKategori.MuhtemelFarkAz,
                >= 65 and <= 83 => DuyusalIslemKategori.TipikPerformans,
                >= 55 and <= 64 => DuyusalIslemKategori.MuhtemelFarkFazla,
                >= 17 and <= 54 => DuyusalIslemKategori.KesinFarkFazla,
                _ => DuyusalIslemKategori.KesinFarkAz
            },

            "DuyusalIslemDavranissalSonuclar" => skor switch
            {
                >= 29 and <= 30 => DuyusalIslemKategori.MuhtemelFarkAz,
                >= 22 and <= 28 => DuyusalIslemKategori.TipikPerformans,
                >= 19 and <= 21 => DuyusalIslemKategori.MuhtemelFarkFazla,
                >= 6 and <= 18 => DuyusalIslemKategori.KesinFarkFazla,
                _ => DuyusalIslemKategori.KesinFarkAz
            },

            "TepkiVermeEsigi" => skor switch
            {
                >= 14 and <= 15 => DuyusalIslemKategori.MuhtemelFarkAz,
                >= 11 and <= 13 => DuyusalIslemKategori.TipikPerformans,
                >= 9 and <= 10 => DuyusalIslemKategori.MuhtemelFarkFazla,
                >= 3 and <= 8 => DuyusalIslemKategori.KesinFarkFazla,
                _ => DuyusalIslemKategori.KesinFarkAz
            },

            _ => DuyusalIslemKategori.TipikPerformans
        };
    }

    /// <summary>
    /// Kategori rengini döndürür
    /// </summary>
    /// <param name="kategori">Kategori</param>
    /// <returns>Bootstrap renk sınıfı</returns>
    public static string KategoriRenginiAl(DuyusalIslemKategori kategori)
    {
        return kategori switch
        {
            DuyusalIslemKategori.KesinFarkAz => "danger",
            DuyusalIslemKategori.MuhtemelFarkAz => "warning",
            DuyusalIslemKategori.TipikPerformans => "success",
            DuyusalIslemKategori.MuhtemelFarkFazla => "info",
            DuyusalIslemKategori.KesinFarkFazla => "primary",
            _ => "secondary"
        };
    }

    /// <summary>
    /// Kategori açıklamasını döndürür
    /// </summary>
    /// <param name="kategori">Kategori</param>
    /// <returns>Açıklama</returns>
    public static string KategoriAciklamasiniAl(DuyusalIslemKategori kategori)
    {
        return kategori switch
        {
            DuyusalIslemKategori.KesinFarkAz => "Diğerlerine göre belirgin şekilde daha az",
            DuyusalIslemKategori.MuhtemelFarkAz => "Diğerlerine göre muhtemelen daha az",
            DuyusalIslemKategori.TipikPerformans => "Normal gelişim aralığı",
            DuyusalIslemKategori.MuhtemelFarkFazla => "Diğerlerinden muhtemelen daha fazla",
            DuyusalIslemKategori.KesinFarkFazla => "Diğerlerinden belirgin şekilde daha fazla",
            _ => "Belirsiz"
        };
    }
}
