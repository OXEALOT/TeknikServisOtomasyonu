using System;

namespace WinFormsApp1.Helpers
{
    /// <summary>
    /// Veri deðiþikliklerini tüm formlara bildiren event yöneticisi
    /// </summary>
    public static class DataChangedEventManager
    {
        // Müþteri verileri deðiþtiðinde tetiklenen event
        public static event EventHandler MusteriDataChanged;

        // Servis verileri deðiþtiðinde tetiklenen event
        public static event EventHandler ServisDataChanged;

        // Cihaz verileri deðiþtiðinde tetiklenen event
        public static event EventHandler CihazDataChanged;

        // Ödeme verileri deðiþtiðinde tetiklenen event
        public static event EventHandler OdemeDataChanged;

        // Teknisyen verileri deðiþtiðinde tetiklenen event
        public static event EventHandler TeknisyenDataChanged;

        // Yedek parça verileri deðiþtiðinde tetiklenen event
        public static event EventHandler YedekParcaDataChanged;

        // Personel verileri deðiþtiðinde tetiklenen event
        public static event EventHandler PersonelDataChanged;

        // Randevu verileri deðiþtiðinde tetiklenen event
        public static event EventHandler RandevuDataChanged;

        /// <summary>
        /// Müþteri verisi deðiþtiðini bildir
        /// </summary>
        public static void OnMusteriDataChanged()
        {
            MusteriDataChanged?.Invoke(null, EventArgs.Empty);
        }

        /// <summary>
        /// Servis verisi deðiþtiðini bildir
        /// </summary>
        public static void OnServisDataChanged()
        {
            ServisDataChanged?.Invoke(null, EventArgs.Empty);
        }

        /// <summary>
        /// Cihaz verisi deðiþtiðini bildir
        /// </summary>
        public static void OnCihazDataChanged()
        {
            CihazDataChanged?.Invoke(null, EventArgs.Empty);
        }

        /// <summary>
        /// Ödeme verisi deðiþtiðini bildir
        /// </summary>
        public static void OnOdemeDataChanged()
        {
            OdemeDataChanged?.Invoke(null, EventArgs.Empty);
        }

        /// <summary>
        /// Teknisyen verisi deðiþtiðini bildir
        /// </summary>
        public static void OnTeknisyenDataChanged()
        {
            TeknisyenDataChanged?.Invoke(null, EventArgs.Empty);
        }

        /// <summary>
        /// Yedek parça verisi deðiþtiðini bildir
        /// </summary>
        public static void OnYedekParcaDataChanged()
        {
            YedekParcaDataChanged?.Invoke(null, EventArgs.Empty);
        }

        /// <summary>
        /// Personel verisi deðiþtiðini bildir
        /// </summary>
        public static void OnPersonelDataChanged()
        {
            PersonelDataChanged?.Invoke(null, EventArgs.Empty);
        }

        /// <summary>
        /// Randevu verisi deðiþtiðini bildir
        /// </summary>
        public static void OnRandevuDataChanged()
        {
            RandevuDataChanged?.Invoke(null, EventArgs.Empty);
        }
    }
}
