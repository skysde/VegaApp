using RehabilitasyonRandevuSistemi.Models.Enums;

namespace RehabilitasyonRandevuSistemi.Extensions
{
    /// <summary>
    /// 🔧 RandevuDurumu enum için extension method'lar
    /// </summary>
    public static class RandevuDurumuExtensions
    {
        /// <summary>
        /// 📝 RandevuDurumu enum'undan string'e dönüştürme
        /// </summary>
        public static string GetDisplayName(this RandevuDurumu durum)
        {
            return durum switch
            {
                RandevuDurumu.Planlandi => "Planlandı",
                RandevuDurumu.Geldi => "Geldi",
                RandevuDurumu.Gelmedi => "Gelmedi", 
                RandevuDurumu.Iptal => "İptal",
                _ => "Belirtilmedi"
            };
        }

        /// <summary>
        /// 🎨 RandevuDurumu enum'undan renk kodu alma (varsayılan)
        /// </summary>
        public static string GetDefaultColorCode(this RandevuDurumu durum)
        {
            return durum switch
            {
                RandevuDurumu.Planlandi => "#007bff",   // Mavi
                RandevuDurumu.Geldi => "#28a745",       // Yeşil
                RandevuDurumu.Gelmedi => "#dc3545",     // Kırmızı
                RandevuDurumu.Iptal => "#ffc107",       // Sarı
                _ => "#6c757d"                         // Gri
            };
        }

        /// <summary>
        /// 🎨 RandevuDurumu enum'undan renk kodu alma (veritabanı tabanlı)
        /// Bu metod artık kullanılmıyor, RenkAyarlariService kullanılmalı
        /// </summary>
        [Obsolete("Bu metod artık kullanılmıyor. RenkAyarlariService.GetRandevuDurumuRenkAsync() kullanın.")]
        public static string GetColorCode(this RandevuDurumu durum)
        {
            return GetDefaultColorCode(durum);
        }

        /// <summary>
        /// 🔢 RandevuDurumu enum'undan ID alma
        /// </summary>
        public static int GetId(this RandevuDurumu durum)
        {
            return (int)durum;
        }

        /// <summary>
        /// 📝 RandevuDurumu enum'undan ToDisplayString (GetDisplayName ile aynı)
        /// </summary>
        public static string ToDisplayString(this RandevuDurumu durum)
        {
            return GetDisplayName(durum);
        }

        /// <summary>
        /// ❌ RandevuDurumu iptal edilmiş mi kontrolü
        /// </summary>
        public static bool IsCancelled(this RandevuDurumu durum)
        {
            return durum == RandevuDurumu.Iptal;
        }

        /// <summary>
        /// 🏷️ RandevuDurumu enum'undan badge class alma
        /// </summary>
        public static string GetBadgeClass(this RandevuDurumu durum)
        {
            return durum switch
            {
                RandevuDurumu.Planlandi => "badge bg-primary",
                RandevuDurumu.Geldi => "badge bg-success",
                RandevuDurumu.Gelmedi => "badge bg-warning",
                RandevuDurumu.Iptal => "badge bg-danger",
                _ => "badge bg-secondary"
            };
        }

        /// <summary>
        /// 🎯 RandevuDurumu enum'undan icon alma
        /// </summary>
        public static string GetIcon(this RandevuDurumu durum)
        {
            return durum switch
            {
                RandevuDurumu.Planlandi => "fas fa-calendar",
                RandevuDurumu.Geldi => "fas fa-check-circle",
                RandevuDurumu.Gelmedi => "fas fa-times-circle",
                RandevuDurumu.Iptal => "fas fa-ban",
                _ => "fas fa-question-circle"
            };
        }

        /// <summary>
        /// 🎨 RandevuDurumu enum'undan renk kodu alma (GetRenkKodu)
        /// </summary>
        public static string GetRenkKodu(this RandevuDurumu durum)
        {
            return GetDefaultColorCode(durum);
        }
    }
}
