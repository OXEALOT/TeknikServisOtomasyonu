using System;
using System.Windows.Forms;
using System.Linq;
using System.Drawing;
using WinFormsApp1.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using WinFormsApp1.Helpers;

namespace WinFormsApp1
{
    public class RaporlamaForm : Form
    {
        private TeknikServisContext db = new TeknikServisContext();
        private TabControl tabRaporlar;
        private DateTimePicker dtpBaslangic;
        private DateTimePicker dtpBitis;
        private Button btnRaporOlustur;
        private DataGridView dgvRapor;
        private Panel pnlOzet;
        private ComboBox cmbRaporTipi;

        public RaporlamaForm()
        {
            InitializeRaporlamaForm();
        }

        private void InitializeRaporlamaForm()
        {
            this.Text = "Raporlama";
            this.Size = new Size(1100, 700);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.None;
            this.BackColor = Color.White;
            this.Padding = new Padding(20);

            var lblBaslik = new Label
            {
                Text = "Raporlama Merkezi",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Color.FromArgb(52, 73, 94),
                AutoSize = true,
                Location = new Point(20, 20)
            };

            // Filtre Paneli
            var pnlFiltre = new Panel
            {
                Location = new Point(20, 60),
                Size = new Size(1040, 60),
                BackColor = Color.FromArgb(248, 249, 250),
                BorderStyle = BorderStyle.FixedSingle
            };

            var lblBaslangic = new Label
            {
                Text = "Başlangıç:",
                Location = new Point(15, 20),
                AutoSize = true,
                Font = new Font("Segoe UI", 10)
            };

            dtpBaslangic = new DateTimePicker
            {
                Location = new Point(90, 17),
                Size = new Size(150, 25),
                Format = DateTimePickerFormat.Short,
                Value = DateTime.Now.AddMonths(-1),
                Font = new Font("Segoe UI", 10)
            };

            var lblBitis = new Label
            {
                Text = "Bitiş:",
                Location = new Point(260, 20),
                AutoSize = true,
                Font = new Font("Segoe UI", 10)
            };

            dtpBitis = new DateTimePicker
            {
                Location = new Point(310, 17),
                Size = new Size(150, 25),
                Format = DateTimePickerFormat.Short,
                Value = DateTime.Now,
                Font = new Font("Segoe UI", 10)
            };

            var lblRaporTipi = new Label
            {
                Text = "Rapor Tipi:",
                Location = new Point(480, 20),
                AutoSize = true,
                Font = new Font("Segoe UI", 10)
            };

            cmbRaporTipi = new ComboBox
            {
                Location = new Point(560, 17),
                Size = new Size(200, 25),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 10)
            };
            cmbRaporTipi.Items.AddRange(new object[]
            {
                "Genel Özet",
                "Servis Kayıtları",
                "Gelir Raporu",
                "Teknisyen Performansı",
                "Müşteri Analizi",
                "Stok Kullanımı",
                "Kronik Sorunlar",
                "Cihaz Tipleri Analizi"
            });
            cmbRaporTipi.SelectedIndex = 0;

            btnRaporOlustur = new Button
            {
                Text = "Rapor Oluştur",
                Location = new Point(780, 14),
                Size = new Size(130, 32),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(52, 73, 94),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnRaporOlustur.FlatAppearance.BorderSize = 0;
            btnRaporOlustur.Click += BtnRaporOlustur_Click;

            var btnExcel = new Button
            {
                Text = "Excel",
                Location = new Point(920, 14),
                Size = new Size(100, 32),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(34, 139, 34),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10),
                Cursor = Cursors.Hand
            };
            btnExcel.FlatAppearance.BorderSize = 0;
            btnExcel.Click += BtnExcel_Click;

            pnlFiltre.Controls.AddRange(new Control[]
            {
                lblBaslangic, dtpBaslangic,
                lblBitis, dtpBitis,
                lblRaporTipi, cmbRaporTipi,
                btnRaporOlustur, btnExcel
            });

            // Özet Kartları Paneli
            pnlOzet = new Panel
            {
                Location = new Point(20, 130),
                Size = new Size(1040, 100),
                BackColor = Color.Transparent
            };

            // DataGridView
            dgvRapor = new DataGridView
            {
                Location = new Point(20, 240),
                Size = new Size(1040, 420),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                RowHeadersVisible = false,
                AllowUserToAddRows = false,
                Font = new Font("Segoe UI", 10),
                ReadOnly = true
            };
            dgvRapor.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvRapor.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(52, 73, 94);
            dgvRapor.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvRapor.ColumnHeadersHeight = 40;
            dgvRapor.EnableHeadersVisualStyles = false;
            dgvRapor.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 249, 250);

            this.Controls.AddRange(new Control[] { lblBaslik, pnlFiltre, pnlOzet, dgvRapor });

            // Başlangıçta genel özet göster
            LoadGenelOzet();
        }

        private Panel CreateOzetKart(string baslik, string deger, Color renk, string icon)
        {
            var kart = new Panel
            {
                Size = new Size(240, 85),
                BackColor = renk,
                Padding = new Padding(15)
            };

            var lblIcon = new Label
            {
                Text = icon,
                Font = new Font("Segoe UI", 24),
                ForeColor = Color.White,
                Location = new Point(15, 20),
                AutoSize = true
            };

            var lblBaslik = new Label
            {
                Text = baslik,
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.FromArgb(255, 255, 255, 200),
                Location = new Point(70, 15),
                AutoSize = true
            };

            var lblDeger = new Label
            {
                Text = deger,
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(70, 40),
                AutoSize = true
            };

            kart.Controls.AddRange(new Control[] { lblIcon, lblBaslik, lblDeger });
            return kart;
        }

        private void LoadGenelOzet()
        {
            if (!DatabaseConnectionHelper.EnsureConnection(db, this))
            {
                MessageBox.Show("Veritabanı bağlantısı kurulamadı. Lütfen bağlantınızı kontrol edin.", 
                    "Bağlantı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var baslangic = dtpBaslangic.Value.Date;
                var bitis = dtpBitis.Value.Date.AddDays(1);

                // Özet istatistikler
                var toplamServis = db.ServisKayitlari
                    .Count(s => s.GirisTarihi >= baslangic && s.GirisTarihi < bitis);

                var tamamlananServis = db.ServisKayitlari
                    .Count(s => s.GirisTarihi >= baslangic && s.GirisTarihi < bitis && s.Durum == "Tamamlandı");

                var toplamGelir = db.Odemeler
                    .Where(o => o.OdemeTarihi >= baslangic && o.OdemeTarihi < bitis)
                    .Sum(o => (decimal?)o.OdemeMiktari) ?? 0;

                var yeniMusteri = db.Musteriler
                    .Count(m => m.KayitTarihi >= baslangic && m.KayitTarihi < bitis);

                // Özet kartları oluştur
                pnlOzet.Controls.Clear();

                var kartServis = CreateOzetKart("Toplam Servis", toplamServis.ToString(), Color.FromArgb(52, 152, 219), "");
                kartServis.Location = new Point(0, 0);

                var kartTamamlanan = CreateOzetKart("Tamamlanan", tamamlananServis.ToString(), Color.FromArgb(46, 204, 113), "");
                kartTamamlanan.Location = new Point(260, 0);

                var kartGelir = CreateOzetKart("Toplam Gelir", $"{toplamGelir:N2} ₺", Color.FromArgb(155, 89, 182), "₺");
                kartGelir.Location = new Point(520, 0);

                var kartMusteri = CreateOzetKart("Yeni Müşteri", yeniMusteri.ToString(), Color.FromArgb(230, 126, 34), "");
                kartMusteri.Location = new Point(780, 0);

                pnlOzet.Controls.AddRange(new Control[] { kartServis, kartTamamlanan, kartGelir, kartMusteri });

                // Genel özet tablosu
                var ozetData = new List<object>();

                // Durum bazlı servis sayıları
                var durumGruplari = db.ServisKayitlari
                    .Where(s => s.GirisTarihi >= baslangic && s.GirisTarihi < bitis)
                    .GroupBy(s => s.Durum)
                    .Select(g => new { Durum = g.Key, Sayi = g.Count() })
                    .ToList();

                foreach (var item in durumGruplari)
                {
                    ozetData.Add(new
                    {
                        Kategori = "Servis Durumu",
                        Aciklama = item.Durum,
                        Deger = item.Sayi.ToString(),
                        Yuzde = toplamServis > 0 ? $"%{(item.Sayi * 100.0 / toplamServis):F1}" : "%0"
                    });
                }

                // Cihaz tipi bazlı servisler
                var cihazGruplari = db.ServisKayitlari
                    .Include(s => s.Cihaz)
                    .Where(s => s.GirisTarihi >= baslangic && s.GirisTarihi < bitis)
                    .GroupBy(s => s.Cihaz.CihazTipi)
                    .Select(g => new { CihazTipi = g.Key, Sayi = g.Count() })
                    .ToList();

                foreach (var item in cihazGruplari)
                {
                    ozetData.Add(new
                    {
                        Kategori = "Cihaz Tipi",
                        Aciklama = item.CihazTipi,
                        Deger = item.Sayi.ToString(),
                        Yuzde = toplamServis > 0 ? $"%{(item.Sayi * 100.0 / toplamServis):F1}" : "%0"
                    });
                }

                dgvRapor.DataSource = ozetData;

                if (dgvRapor.Columns["Kategori"] != null)
                    dgvRapor.Columns["Kategori"].HeaderText = "Kategori";
                if (dgvRapor.Columns["Aciklama"] != null)
                    dgvRapor.Columns["Aciklama"].HeaderText = "Açıklama";
                if (dgvRapor.Columns["Deger"] != null)
                    dgvRapor.Columns["Deger"].HeaderText = "Değer";
                if (dgvRapor.Columns["Yuzde"] != null)
                    dgvRapor.Columns["Yuzde"].HeaderText = "Yüzde";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Rapor yüklenirken hata: {ex.Message}", "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadServisRaporu()
        {
            if (!DatabaseConnectionHelper.EnsureConnection(db, this))
            {
                MessageBox.Show("Veritabanı bağlantısı kurulamadı. Lütfen bağlantınızı kontrol edin.", 
                    "Bağlantı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var baslangic = dtpBaslangic.Value.Date;
                var bitis = dtpBitis.Value.Date.AddDays(1);

                var servisler = db.ServisKayitlari
                    .Include(s => s.Musteri)
                    .Include(s => s.Cihaz)
                    .Include(s => s.Personel)
                    .Where(s => s.GirisTarihi >= baslangic && s.GirisTarihi < bitis)
                    .OrderByDescending(s => s.GirisTarihi)
                    .Select(s => new
                    {
                        s.ServisID,
                        MusteriAdi = s.Musteri.Ad + " " + s.Musteri.Soyad,
                        Cihaz = s.Cihaz.Marka + " " + s.Cihaz.Model,
                        s.Cihaz.CihazTipi,
                        Teknisyen = s.Personel.Ad + " " + s.Personel.Soyad,
                        s.ArizaTanimi,
                        s.Durum,
                        s.GirisTarihi,
                        s.CikisTarihi,
                        s.ToplamTutar
                    })
                    .ToList();

                dgvRapor.DataSource = servisler;

                // Sütun başlıkları
                FormatColumns(new Dictionary<string, string>
                {
                    {"ServisID", "Servis No"},
                    {"MusteriAdi", "Müşteri"},
                    {"CihazTipi", "Cihaz Tipi"},
                    {"ArizaTanimi", "Arıza"},
                    {"GirisTarihi", "Giriş Tarihi"},
                    {"CikisTarihi", "Çıkış Tarihi"},
                    {"ToplamTutar", "Tutar"}
                });

                UpdateOzetKartlari(servisler.Count, 
                    servisler.Count(s => s.Durum == "Tamamlandı"),
                    servisler.Sum(s => s.ToplamTutar));
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Servis raporu yüklenirken hata: {ex.Message}", "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadGelirRaporu()
        {
            if (!DatabaseConnectionHelper.EnsureConnection(db, this))
            {
                MessageBox.Show("Veritabanı bağlantısı kurulamadı. Lütfen bağlantınızı kontrol edin.", 
                    "Bağlantı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var baslangic = dtpBaslangic.Value.Date;
                var bitis = dtpBitis.Value.Date.AddDays(1);

                var odemeler = db.Odemeler
                    .Include(o => o.ServisKayit)
                        .ThenInclude(s => s.Musteri)
                    .Where(o => o.OdemeTarihi >= baslangic && o.OdemeTarihi < bitis)
                    .OrderByDescending(o => o.OdemeTarihi)
                    .Select(o => new
                    {
                        o.OdemeID,
                        o.ServisID,
                        MusteriAdi = o.ServisKayit.Musteri.Ad + " " + o.ServisKayit.Musteri.Soyad,
                        o.OdemeTuru,
                        o.OdemeMiktari,
                        o.OdemeTarihi,
                        o.Aciklama
                    })
                    .ToList();

                dgvRapor.DataSource = odemeler;

                FormatColumns(new Dictionary<string, string>
                {
                    {"OdemeID", "Ödeme No"},
                    {"ServisID", "Servis No"},
                    {"MusteriAdi", "Müşteri"},
                    {"OdemeTuru", "Ödeme Türü"},
                    {"OdemeMiktari", "Miktar"},
                    {"OdemeTarihi", "Tarih"},
                    {"Aciklama", "Açıklama"}
                });

                // Ödeme türüne göre grupla
                var nakit = odemeler.Where(o => o.OdemeTuru == "Nakit").Sum(o => o.OdemeMiktari);
                var krediKarti = odemeler.Where(o => o.OdemeTuru == "Kredi Kartı").Sum(o => o.OdemeMiktari);
                var havale = odemeler.Where(o => o.OdemeTuru == "Havale/EFT").Sum(o => o.OdemeMiktari);
                var toplam = odemeler.Sum(o => o.OdemeMiktari);

                pnlOzet.Controls.Clear();
                var kartNakit = CreateOzetKart("Nakit", $"{nakit:N2} ?", Color.FromArgb(46, 204, 113), "??");
                kartNakit.Location = new Point(0, 0);

                var kartKredi = CreateOzetKart("Kredi Kartı", $"{krediKarti:N2} ?", Color.FromArgb(52, 152, 219), "??");
                kartKredi.Location = new Point(260, 0);

                var kartHavale = CreateOzetKart("Havale/EFT", $"{havale:N2} ?", Color.FromArgb(155, 89, 182), "??");
                kartHavale.Location = new Point(520, 0);

                var kartToplam = CreateOzetKart("Toplam Gelir", $"{toplam:N2} ?", Color.FromArgb(230, 126, 34), "??");
                kartToplam.Location = new Point(780, 0);

                pnlOzet.Controls.AddRange(new Control[] { kartNakit, kartKredi, kartHavale, kartToplam });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Gelir raporu yüklenirken hata: {ex.Message}", "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadTeknisyenPerformans()
        {
            if (!DatabaseConnectionHelper.EnsureConnection(db, this))
            {
                MessageBox.Show("Veritabanı bağlantısı kurulamadı. Lütfen bağlantınızı kontrol edin.", 
                    "Bağlantı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var baslangic = dtpBaslangic.Value.Date;
                var bitis = dtpBitis.Value.Date.AddDays(1);

                var performans = db.ServisKayitlari
                    .Include(s => s.Personel)
                    .Where(s => s.GirisTarihi >= baslangic && s.GirisTarihi < bitis)
                    .GroupBy(s => new { s.PersonelID, s.Personel.Ad, s.Personel.Soyad })
                    .Select(g => new
                    {
                        Teknisyen = g.Key.Ad + " " + g.Key.Soyad,
                        ToplamServis = g.Count(),
                        TamamlananServis = g.Count(s => s.Durum == "Tamamlandı"),
                        DevamEdenServis = g.Count(s => s.Durum != "Tamamlandı" && s.Durum != "İptal"),
                        ToplamCiro = g.Sum(s => s.ToplamTutar),
                        OrtalamaSure = g.Where(s => s.CikisTarihi.HasValue)
                            .Average(s => (double?)EF.Functions.DateDiffDay(s.GirisTarihi, s.CikisTarihi.Value)) ?? 0
                    })
                    .OrderByDescending(x => x.ToplamServis)
                    .ToList();

                dgvRapor.DataSource = performans;

                FormatColumns(new Dictionary<string, string>
                {
                    {"ToplamServis", "Toplam Servis"},
                    {"TamamlananServis", "Tamamlanan"},
                    {"DevamEdenServis", "Devam Eden"},
                    {"ToplamCiro", "Toplam Ciro"},
                    {"OrtalamaSure", "Ort. Süre (Gün)"}
                });

                var enCokServis = performans.FirstOrDefault()?.Teknisyen ?? "-";
                var toplamServis = performans.Sum(p => p.ToplamServis);
                var toplamCiro = performans.Sum(p => p.ToplamCiro);

                pnlOzet.Controls.Clear();
                var kart1 = CreateOzetKart("Teknisyen Sayısı", performans.Count.ToString(), Color.FromArgb(52, 152, 219), "?????");
                kart1.Location = new Point(0, 0);

                var kart2 = CreateOzetKart("Toplam Servis", toplamServis.ToString(), Color.FromArgb(46, 204, 113), "??");
                kart2.Location = new Point(260, 0);

                var kart3 = CreateOzetKart("Toplam Ciro", $"{toplamCiro:N2} ?", Color.FromArgb(155, 89, 182), "??");
                kart3.Location = new Point(520, 0);

                var kart4 = CreateOzetKart("En Aktif", enCokServis.Length > 15 ? enCokServis.Substring(0, 15) + "..." : enCokServis, 
                    Color.FromArgb(230, 126, 34), "??");
                kart4.Location = new Point(780, 0);

                pnlOzet.Controls.AddRange(new Control[] { kart1, kart2, kart3, kart4 });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Teknisyen performans raporu yüklenirken hata: {ex.Message}", "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadMusteriAnalizi()
        {
            if (!DatabaseConnectionHelper.EnsureConnection(db, this))
            {
                MessageBox.Show("Veritabanı bağlantısı kurulamadı. Lütfen bağlantınızı kontrol edin.", 
                    "Bağlantı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var baslangic = dtpBaslangic.Value.Date;
                var bitis = dtpBitis.Value.Date.AddDays(1);

                var musteriAnaliz = db.ServisKayitlari
                    .Include(s => s.Musteri)
                    .Where(s => s.GirisTarihi >= baslangic && s.GirisTarihi < bitis)
                    .GroupBy(s => new { s.MusteriID, s.Musteri.Ad, s.Musteri.Soyad, s.Musteri.Telefon })
                    .Select(g => new
                    {
                        Musteri = g.Key.Ad + " " + g.Key.Soyad,
                        Telefon = g.Key.Telefon,
                        ServisSayisi = g.Count(),
                        ToplamHarcama = g.Sum(s => s.ToplamTutar),
                        SonServisTarihi = g.Max(s => s.GirisTarihi)
                    })
                    .OrderByDescending(x => x.ServisSayisi)
                    .Take(50)
                    .ToList();

                dgvRapor.DataSource = musteriAnaliz;

                FormatColumns(new Dictionary<string, string>
                {
                    {"Musteri", "Müşteri"},
                    {"ServisSayisi", "Servis Sayısı"},
                    {"ToplamHarcama", "Toplam Harcama"},
                    {"SonServisTarihi", "Son Servis"}
                });

                var toplamMusteri = musteriAnaliz.Count;
                var toplamHarcama = musteriAnaliz.Sum(m => m.ToplamHarcama);
                var ortHarcama = toplamMusteri > 0 ? toplamHarcama / toplamMusteri : 0;

                pnlOzet.Controls.Clear();
                var kart1 = CreateOzetKart("Müşteri Sayısı", toplamMusteri.ToString(), Color.FromArgb(52, 152, 219), "??");
                kart1.Location = new Point(0, 0);

                var kart2 = CreateOzetKart("Toplam Harcama", $"{toplamHarcama:N2} ?", Color.FromArgb(46, 204, 113), "??");
                kart2.Location = new Point(260, 0);

                var kart3 = CreateOzetKart("Ort. Harcama", $"{ortHarcama:N2} ?", Color.FromArgb(155, 89, 182), "??");
                kart3.Location = new Point(520, 0);

                pnlOzet.Controls.AddRange(new Control[] { kart1, kart2, kart3 });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Müşteri analizi yüklenirken hata: {ex.Message}", "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadStokKullanimi()
        {
            if (!DatabaseConnectionHelper.EnsureConnection(db, this))
            {
                MessageBox.Show("Veritabanı bağlantısı kurulamadı. Lütfen bağlantınızı kontrol edin.", 
                    "Bağlantı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var baslangic = dtpBaslangic.Value.Date;
                var bitis = dtpBitis.Value.Date.AddDays(1);

                var stokKullanim = db.KullanilanParcalar
                    .Include(k => k.YedekParca)
                    .Where(k => k.KullanimTarihi >= baslangic && k.KullanimTarihi < bitis)
                    .GroupBy(k => new { k.ParcaID, k.YedekParca.ParcaAdi, k.YedekParca.Marka, k.YedekParca.StokKodu })
                    .Select(g => new
                    {
                        StokKodu = g.Key.StokKodu,
                        ParcaAdi = g.Key.ParcaAdi,
                        Marka = g.Key.Marka,
                        KullanilanMiktar = g.Sum(k => k.Miktar),
                        ToplamTutar = g.Sum(k => k.ToplamFiyat),
                        KullanimSayisi = g.Count()
                    })
                    .OrderByDescending(x => x.KullanilanMiktar)
                    .ToList();

                dgvRapor.DataSource = stokKullanim;

                FormatColumns(new Dictionary<string, string>
                {
                    {"StokKodu", "Stok Kodu"},
                    {"ParcaAdi", "Parça Adı"},
                    {"KullanilanMiktar", "Kullanılan Miktar"},
                    {"ToplamTutar", "Toplam Tutar"},
                    {"KullanimSayisi", "Kullanım Sayısı"}
                });

                var toplamParca = stokKullanim.Sum(s => s.KullanilanMiktar);
                var toplamTutar = stokKullanim.Sum(s => s.ToplamTutar);
                var enCokKullanilanParca = stokKullanim.FirstOrDefault()?.ParcaAdi ?? "-";

                pnlOzet.Controls.Clear();
                var kart1 = CreateOzetKart("Farklı Parça", stokKullanim.Count.ToString(), Color.FromArgb(52, 152, 219), "??");
                kart1.Location = new Point(0, 0);

                var kart2 = CreateOzetKart("Toplam Kullanım", toplamParca.ToString(), Color.FromArgb(46, 204, 113), "??");
                kart2.Location = new Point(260, 0);

                var kart3 = CreateOzetKart("Toplam Tutar", $"{toplamTutar:N2} ?", Color.FromArgb(155, 89, 182), "??");
                kart3.Location = new Point(520, 0);

                pnlOzet.Controls.AddRange(new Control[] { kart1, kart2, kart3 });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Stok kullanım raporu yüklenirken hata: {ex.Message}", "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadKronikSorunlar()
        {
            if (!DatabaseConnectionHelper.EnsureConnection(db, this))
            {
                MessageBox.Show("Veritabanı bağlantısı kurulamadı. Lütfen bağlantınızı kontrol edin.", 
                    "Bağlantı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var kronikCihazlar = db.Cihazlar
                    .Include(c => c.Musteri)
                    .Include(c => c.ServisKayitlari)
                    .Where(c => c.KronikSorun || c.ServisKayitlari.Count >= 2)
                    .Select(c => new
                    {
                        c.CihazID,
                        MusteriAdi = c.Musteri.Ad + " " + c.Musteri.Soyad,
                        c.CihazTipi,
                        c.Marka,
                        c.Model,
                        c.SeriNo,
                        ServisSayisi = c.ServisKayitlari.Count,
                        c.KronikSorunAciklama,
                        SonServisTarihi = c.ServisKayitlari.Max(s => (DateTime?)s.GirisTarihi)
                    })
                    .OrderByDescending(x => x.ServisSayisi)
                    .ToList();

                dgvRapor.DataSource = kronikCihazlar;

                FormatColumns(new Dictionary<string, string>
                {
                    {"CihazID", "Cihaz ID"},
                    {"MusteriAdi", "Müşteri"},
                    {"CihazTipi", "Cihaz Tipi"},
                    {"SeriNo", "Seri No"},
                    {"ServisSayisi", "Servis Sayısı"},
                    {"KronikSorunAciklama", "Kronik Sorun Açıklaması"},
                    {"SonServisTarihi", "Son Servis"}
                });

                pnlOzet.Controls.Clear();
                var kart1 = CreateOzetKart("Kronik Cihaz", kronikCihazlar.Count.ToString(), Color.FromArgb(220, 53, 69), "??");
                kart1.Location = new Point(0, 0);

                var kart2 = CreateOzetKart("Toplam Servis", kronikCihazlar.Sum(c => c.ServisSayisi).ToString(), 
                    Color.FromArgb(255, 193, 7), "??");
                kart2.Location = new Point(260, 0);

                pnlOzet.Controls.AddRange(new Control[] { kart1, kart2 });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Kronik sorunlar raporu yüklenirken hata: {ex.Message}", "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadCihazTipleriAnalizi()
        {
            if (!DatabaseConnectionHelper.EnsureConnection(db, this))
            {
                MessageBox.Show("Veritabanı bağlantısı kurulamadı. Lütfen bağlantınızı kontrol edin.", 
                    "Bağlantı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var baslangic = dtpBaslangic.Value.Date;
                var bitis = dtpBitis.Value.Date.AddDays(1);

                var cihazAnaliz = db.ServisKayitlari
                    .Include(s => s.Cihaz)
                    .Where(s => s.GirisTarihi >= baslangic && s.GirisTarihi < bitis)
                    .GroupBy(s => s.Cihaz.CihazTipi)
                    .Select(g => new
                    {
                        CihazTipi = g.Key,
                        ServisSayisi = g.Count(),
                        ToplamCiro = g.Sum(s => s.ToplamTutar),
                        TamamlananServis = g.Count(s => s.Durum == "Tamamlandı"),
                        OrtalamaTutar = g.Average(s => s.ToplamTutar)
                    })
                    .OrderByDescending(x => x.ServisSayisi)
                    .ToList();

                dgvRapor.DataSource = cihazAnaliz;

                FormatColumns(new Dictionary<string, string>
                {
                    {"CihazTipi", "Cihaz Tipi"},
                    {"ServisSayisi", "Servis Sayısı"},
                    {"ToplamCiro", "Toplam Ciro"},
                    {"TamamlananServis", "Tamamlanan"},
                    {"OrtalamaTutar", "Ort. Tutar"}
                });

                var toplamServis = cihazAnaliz.Sum(c => c.ServisSayisi);
                var toplamCiro = cihazAnaliz.Sum(c => c.ToplamCiro);
                var enCokServisliTip = cihazAnaliz.FirstOrDefault()?.CihazTipi ?? "-";

                pnlOzet.Controls.Clear();
                var kart1 = CreateOzetKart("Cihaz Tipi Sayısı", cihazAnaliz.Count.ToString(), Color.FromArgb(52, 152, 219), "??");
                kart1.Location = new Point(0, 0);

                var kart2 = CreateOzetKart("Toplam Servis", toplamServis.ToString(), Color.FromArgb(46, 204, 113), "??");
                kart2.Location = new Point(260, 0);

                var kart3 = CreateOzetKart("Toplam Ciro", $"{toplamCiro:N2} ?", Color.FromArgb(155, 89, 182), "??");
                kart3.Location = new Point(520, 0);

                var kart4 = CreateOzetKart("En Popüler", enCokServisliTip, Color.FromArgb(230, 126, 34), "??");
                kart4.Location = new Point(780, 0);

                pnlOzet.Controls.AddRange(new Control[] { kart1, kart2, kart3, kart4 });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Cihaz tipleri analizi yüklenirken hata: {ex.Message}", "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormatColumns(Dictionary<string, string> columnHeaders)
        {
            foreach (var kvp in columnHeaders)
            {
                if (dgvRapor.Columns[kvp.Key] != null)
                    dgvRapor.Columns[kvp.Key].HeaderText = kvp.Value;
            }
        }

        private void UpdateOzetKartlari(int toplamServis, int tamamlanan, decimal toplamTutar)
        {
            pnlOzet.Controls.Clear();

            var kart1 = CreateOzetKart("Toplam Servis", toplamServis.ToString(), Color.FromArgb(52, 152, 219), "??");
            kart1.Location = new Point(0, 0);

            var kart2 = CreateOzetKart("Tamamlanan", tamamlanan.ToString(), Color.FromArgb(46, 204, 113), "?");
            kart2.Location = new Point(260, 0);

            var kart3 = CreateOzetKart("Toplam Tutar", $"{toplamTutar:N2} ?", Color.FromArgb(155, 89, 182), "??");
            kart3.Location = new Point(520, 0);

            var basariOrani = toplamServis > 0 ? (tamamlanan * 100.0 / toplamServis) : 0;
            var kart4 = CreateOzetKart("Başarı Oranı", $"%{basariOrani:F1}", Color.FromArgb(230, 126, 34), "??");
            kart4.Location = new Point(780, 0);

            pnlOzet.Controls.AddRange(new Control[] { kart1, kart2, kart3, kart4 });
        }

        private void BtnRaporOlustur_Click(object sender, EventArgs e)
        {
            var raporTipi = cmbRaporTipi.SelectedItem?.ToString() ?? "Genel Özet";

            switch (raporTipi)
            {
                case "Genel Özet":
                    LoadGenelOzet();
                    break;
                case "Servis Kayıtları":
                    LoadServisRaporu();
                    break;
                case "Gelir Raporu":
                    LoadGelirRaporu();
                    break;
                case "Teknisyen Performansı":
                    LoadTeknisyenPerformans();
                    break;
                case "Müşteri Analizi":
                    LoadMusteriAnalizi();
                    break;
                case "Stok Kullanımı":
                    LoadStokKullanimi();
                    break;
                case "Kronik Sorunlar":
                    LoadKronikSorunlar();
                    break;
                case "Cihaz Tipleri Analizi":
                    LoadCihazTipleriAnalizi();
                    break;
            }
        }

        private void BtnExcel_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvRapor.Rows.Count == 0)
                {
                    MessageBox.Show("Dışa aktarılacak veri bulunmamaktadır.", "Uyarı",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using (SaveFileDialog sfd = new SaveFileDialog())
                {
                    sfd.Filter = "CSV Dosyası|*.csv|Tüm Dosyalar|*.*";
                    sfd.Title = "Raporu Kaydet";
                    sfd.FileName = $"Rapor_{cmbRaporTipi.SelectedItem}_{DateTime.Now:yyyyMMdd_HHmmss}.csv";

                    if (sfd.ShowDialog() == DialogResult.OK)
                    {
                        using (var sw = new System.IO.StreamWriter(sfd.FileName, false, System.Text.Encoding.UTF8))
                        {
                            // Başlıkları yaz
                            var headers = new List<string>();
                            foreach (DataGridViewColumn col in dgvRapor.Columns)
                            {
                                if (col.Visible)
                                    headers.Add(col.HeaderText);
                            }
                            sw.WriteLine(string.Join(";", headers));

                            // Verileri yaz
                            foreach (DataGridViewRow row in dgvRapor.Rows)
                            {
                                var values = new List<string>();
                                foreach (DataGridViewCell cell in row.Cells)
                                {
                                    if (dgvRapor.Columns[cell.ColumnIndex].Visible)
                                    {
                                        var value = cell.Value?.ToString() ?? "";
                                        // CSV için tırnak içine al
                                        if (value.Contains(";") || value.Contains("\"") || value.Contains("\n"))
                                            value = $"\"{value.Replace("\"", "\"\"")}\"";
                                        values.Add(value);
                                    }
                                }
                                sw.WriteLine(string.Join(";", values));
                            }
                        }

                        MessageBox.Show($"Rapor başarıyla kaydedildi:\n{sfd.FileName}", "Bilgi",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Rapor dışa aktarılırken hata: {ex.Message}", "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db?.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
