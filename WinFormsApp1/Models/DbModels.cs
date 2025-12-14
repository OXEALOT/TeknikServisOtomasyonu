using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace WinFormsApp1.Models
{
    public class TeknikServisContext : DbContext
    {
        public DbSet<Musteri> Musteriler { get; set; }
        public DbSet<Personel> Personel { get; set; }
        public DbSet<Cihaz> Cihazlar { get; set; }
        public DbSet<ServisKayit> ServisKayitlari { get; set; }
        public DbSet<YedekParca> YedekParcalar { get; set; }
        public DbSet<KullanilanParca> KullanilanParcalar { get; set; }
        public DbSet<Randevu> Randevular { get; set; }
        public DbSet<Odeme> Odemeler { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Server=(localdb)\mssqllocaldb;Database=TeknikServisDB;Trusted_Connection=True");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Odeme>()
                .HasOne(o => o.ServisKayit)
                .WithMany(s => s.Odemeler)
                .HasForeignKey(o => o.ServisID)
                .OnDelete(DeleteBehavior.Cascade);

            // Müþteri silindiðinde iliþkili kayýtlarý da sil
            modelBuilder.Entity<Cihaz>()
                .HasOne(c => c.Musteri)
                .WithMany(m => m.Cihazlar)
                .HasForeignKey(c => c.MusteriID)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Randevu>()
                .HasOne(r => r.Musteri)
                .WithMany(m => m.Randevular)
                .HasForeignKey(r => r.MusteriID)
                .OnDelete(DeleteBehavior.Cascade);

            // Cihaz silindiðinde iliþkili servis kayýtlarýný da sil
            modelBuilder.Entity<ServisKayit>()
                .HasOne(s => s.Cihaz)
                .WithMany(c => c.ServisKayitlari)
                .HasForeignKey(s => s.CihazID)
                .OnDelete(DeleteBehavior.Cascade);

            base.OnModelCreating(modelBuilder);
        }
    }

    public class Musteri
    {
        [Key]
        public int MusteriID { get; set; }
        public string Ad { get; set; }
        public string Soyad { get; set; }
        public string Telefon { get; set; }
        public string? Email { get; set; }
        public string? Adres { get; set; }
        public string? Sehir { get; set; }
        public string? Notlar { get; set; }
        public DateTime KayitTarihi { get; set; }

        public virtual ICollection<Cihaz> Cihazlar { get; set; }
        public virtual ICollection<Randevu> Randevular { get; set; }
    }

    public class Personel
    {
        [Key]
        public int PersonelID { get; set; }
        public string Ad { get; set; }
        public string Soyad { get; set; }
        public string Telefon { get; set; }
        public string Email { get; set; }
        public string Pozisyon { get; set; }
        public string KullaniciAdi { get; set; }
        public string Sifre { get; set; }
        public bool AktifMi { get; set; }
        public DateTime KayitTarihi { get; set; }

        public virtual ICollection<ServisKayit> ServisKayitlari { get; set; }
    }

    public class Cihaz
    {
        [Key]
        public int CihazID { get; set; }
        public int MusteriID { get; set; }
        public string CihazTipi { get; set; }
        public string Marka { get; set; }
        public string Model { get; set; }
        public string? SeriNo { get; set; }
        public string? IMEI { get; set; }
        public DateTime KayitTarihi { get; set; }
        public bool KronikSorun { get; set; } = false;
        public string? KronikSorunAciklama { get; set; }

        public virtual Musteri Musteri { get; set; }
        public virtual ICollection<ServisKayit> ServisKayitlari { get; set; }
    }

    public class ServisKayit
    {
        [Key]
        public int ServisID { get; set; }
        public int MusteriID { get; set; }
        public int CihazID { get; set; }
        public int PersonelID { get; set; }
        public string ArizaTanimi { get; set; }
        public string YapilanIslem { get; set; }
        public DateTime GirisTarihi { get; set; }
        public DateTime? CikisTarihi { get; set; }
        public decimal ToplamTutar { get; set; }
        public string Durum { get; set; }
        public string Notlar { get; set; }

        public virtual Musteri Musteri { get; set; }
        public virtual Cihaz Cihaz { get; set; }
        public virtual Personel Personel { get; set; }
        public virtual ICollection<KullanilanParca> KullanilanParcalar { get; set; }
        public virtual ICollection<Odeme> Odemeler { get; set; }
    }

    public class YedekParca
    {
        [Key]
        public int ParcaID { get; set; }
        public string ParcaAdi { get; set; }
        public string StokKodu { get; set; }
        public string Marka { get; set; }
        public int StokMiktari { get; set; }
        public decimal BirimFiyat { get; set; }

        public virtual ICollection<KullanilanParca> KullanilanParcalar { get; set; }
    }

    public class KullanilanParca
    {
        [Key]
        public int KullanimID { get; set; }
        public int ServisID { get; set; }
        public int ParcaID { get; set; }
        public int Miktar { get; set; }
        public decimal BirimFiyat { get; set; }
        public decimal ToplamFiyat { get; set; }
        public DateTime KullanimTarihi { get; set; }

        public virtual ServisKayit ServisKayit { get; set; }
        public virtual YedekParca YedekParca { get; set; }
    }

    public class Randevu
    {
        [Key]
        public int RandevuID { get; set; }
        public int MusteriID { get; set; }
        public DateTime RandevuTarihi { get; set; }
        public string ArizaBilgisi { get; set; }
        public string Durum { get; set; }
        public DateTime? OlusturmaTarihi { get; set; }

        public virtual Musteri Musteri { get; set; }
    }

    public class Odeme
    {
        [Key]
        public int OdemeID { get; set; }
        public int ServisID { get; set; }
        public decimal OdemeMiktari { get; set; }
        public string OdemeTuru { get; set; }
        public DateTime OdemeTarihi { get; set; }
        public string Aciklama { get; set; }

        public virtual ServisKayit ServisKayit { get; set; }
    }
}