using System;
using System.Windows.Forms;
using System.Drawing;
using System.Linq;
using WinFormsApp1.Models;
using Microsoft.EntityFrameworkCore;
using WinFormsApp1.Helpers;

namespace WinFormsApp1
{
    public class OdemeForm : Form
    {
        private TeknikServisContext db = new TeknikServisContext();
        private DataGridView dgvOdemeler;
        private ComboBox cmbServis, cmbOdemeTuru;
        private NumericUpDown nudOdemeMiktari;
        private TextBox txtAciklama;

        public OdemeForm()
        {
            InitializeOdemeForm();
            
            // Event'lere abone ol
            DataChangedEventManager.OdemeDataChanged += OnOdemeDataChanged;
            DataChangedEventManager.ServisDataChanged += OnServisDataChanged;
            
            this.FormClosed += (s, e) =>
            {
                DataChangedEventManager.OdemeDataChanged -= OnOdemeDataChanged;
                DataChangedEventManager.ServisDataChanged -= OnServisDataChanged;
            };
        }

        private void OnOdemeDataChanged(object sender, EventArgs e)
        {
            LoadOdemeler();
        }

        private void OnServisDataChanged(object sender, EventArgs e)
        {
            LoadServisler();
        }

        private void InitializeOdemeForm()
        {
            this.Text = "Ödeme Yönetimi";
            this.Size = new Size(1100, 700);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.None;
            this.BackColor = Color.White;
            this.Padding = new Padding(20);

            var lblBaslik = new Label
            {
                Text = "Ödeme Yönetimi",
                Font = new Font("Segoe UI", 16, FontStyle.Regular),
                AutoSize = true,
                Location = new Point(20, 20)
            };

            // Ödeme bilgi girişi için kontroller
            var grpOdeme = new GroupBox
            {
                Text = "Ödeme Bilgileri",
                Location = new Point(20, 70),
                Size = new Size(350, 570),
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };

            var lblServis = CreateLabel("Servis Kaydı:", 30);
            cmbServis = new ComboBox
            {
                Location = new Point(130, 30),
                Size = new Size(200, 25),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 10)
            };

            var lblOdemeMiktari = CreateLabel("Ödeme Miktarı:", 70);
            nudOdemeMiktari = new NumericUpDown
            {
                Location = new Point(130, 70),
                Size = new Size(200, 25),
                Font = new Font("Segoe UI", 10),
                Maximum = 1000000,
                DecimalPlaces = 2,
                ThousandsSeparator = true
            };

            var lblOdemeTuru = CreateLabel("Ödeme Türü:", 110);
            cmbOdemeTuru = new ComboBox
            {
                Location = new Point(130, 110),
                Size = new Size(200, 25),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 10)
            };
            cmbOdemeTuru.Items.AddRange(new object[] { "Nakit", "Kredi Kartı", "Havale/EFT", "Çek" });

            var lblAciklama = CreateLabel("Açıklama:", 150);
            txtAciklama = new TextBox
            {
                Location = new Point(130, 150),
                Size = new Size(200, 100),
                Font = new Font("Segoe UI", 10),
                Multiline = true,
                ScrollBars = ScrollBars.Vertical
            };

            // Butonlar
            var btnEkle = new Button
            {
                Text = "Ödeme Al",
                Location = new Point(20, 270),
                Size = new Size(150, 35),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(40, 167, 69),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnEkle.FlatAppearance.BorderSize = 0;
            btnEkle.Click += BtnEkle_Click;

            var btnSil = new Button
            {
                Text = "Sil",
                Location = new Point(180, 270),
                Size = new Size(150, 35),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(220, 53, 69),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10),
                Cursor = Cursors.Hand
            };
            btnSil.FlatAppearance.BorderSize = 0;
            btnSil.Click += BtnSil_Click;

            var btnTemizle = new Button
            {
                Text = "Temizle",
                Location = new Point(20, 315),
                Size = new Size(310, 35),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(108, 117, 125),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10),
                Cursor = Cursors.Hand
            };
            btnTemizle.FlatAppearance.BorderSize = 0;
            btnTemizle.Click += (s, ev) => TemizleFormu();

            // Özet Bilgileri
            var pnlOzet = new Panel
            {
                Location = new Point(20, 370),
                Size = new Size(310, 150),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.FromArgb(248, 249, 250)
            };

            var lblOzetBaslik = new Label
            {
                Text = "Ödeme Özeti",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Location = new Point(10, 10),
                AutoSize = true
            };

            var lblToplamOdeme = new Label
            {
                Text = "Toplam Ödeme: 0,00 ₺",
                Font = new Font("Segoe UI", 10),
                Location = new Point(10, 45),
                AutoSize = true,
                Name = "lblToplamOdeme"
            };

            var lblOdemeSayisi = new Label
            {
                Text = "Ödeme Sayısı: 0",
                Font = new Font("Segoe UI", 10),
                Location = new Point(10, 70),
                AutoSize = true,
                Name = "lblOdemeSayisi"
            };

            var lblBugunkuOdeme = new Label
            {
                Text = "Bugünkü Ödemeler: 0,00 ₺",
                Font = new Font("Segoe UI", 10),
                Location = new Point(10, 95),
                AutoSize = true,
                Name = "lblBugunkuOdeme"
            };

            pnlOzet.Controls.AddRange(new Control[] { 
                lblOzetBaslik, lblToplamOdeme, lblOdemeSayisi, lblBugunkuOdeme 
            });

            // DataGridView
            dgvOdemeler = new DataGridView
            {
                Location = new Point(390, 70),
                Size = new Size(680, 570),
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
            dgvOdemeler.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvOdemeler.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(52, 73, 94);
            dgvOdemeler.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvOdemeler.ColumnHeadersHeight = 40;
            dgvOdemeler.SelectionChanged += DgvOdemeler_SelectionChanged;

            // Kontrolleri gruba ekle
            grpOdeme.Controls.AddRange(new Control[]
            {
                lblServis, cmbServis,
                lblOdemeMiktari, nudOdemeMiktari,
                lblOdemeTuru, cmbOdemeTuru,
                lblAciklama, txtAciklama,
                btnEkle, btnSil, btnTemizle,
                pnlOzet
            });

            // Kontrolleri forma ekle
            this.Controls.AddRange(new Control[] { lblBaslik, grpOdeme, dgvOdemeler });

            // Servisleri yükle
            LoadServisler();
            // Ödemeleri yükle
            LoadOdemeler();
        }

        private Label CreateLabel(string text, int top)
        {
            return new Label
            {
                Text = text,
                Location = new Point(20, top),
                AutoSize = true,
                Font = new Font("Segoe UI", 10)
            };
        }

        private void TemizleFormu()
        {
            if (cmbServis.Items.Count > 0)
                cmbServis.SelectedIndex = -1;
            nudOdemeMiktari.Value = 0;
            if (cmbOdemeTuru.Items.Count > 0)
                cmbOdemeTuru.SelectedIndex = -1;
            txtAciklama.Clear();
            dgvOdemeler.ClearSelection();
        }

        private bool _servisEventAttached = false;

        private void LoadServisler()
        {
            try
            {
                var servisler = db.ServisKayitlari
                    .Include(s => s.Musteri)
                    .Include(s => s.Cihaz)
                    .Where(s => s.Durum != "İptal")
                    .OrderByDescending(s => s.GirisTarihi)
                    .Select(s => new
                    {
                        s.ServisID,
                        Bilgi = $"#{s.ServisID} - {s.Musteri.Ad} {s.Musteri.Soyad} - {s.Cihaz.Marka} {s.Cihaz.Model}"
                    })
                    .ToList();

                if (servisler.Count == 0)
                {
                    return;
                }

                cmbServis.DataSource = servisler;
                cmbServis.DisplayMember = "Bilgi";
                cmbServis.ValueMember = "ServisID";
                cmbServis.SelectedIndex = -1;
                
                // Servis seçildiğinde tutarı otomatik getir - sadece bir kez ekle
                if (!_servisEventAttached)
                {
                    cmbServis.SelectedIndexChanged += CmbServis_SelectedIndexChanged;
                    _servisEventAttached = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Servis listesi yüklenirken hata oluştu: {ex.Message}",
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadOdemeler()
        {
            try
            {
                var odemeler = db.Odemeler
                    .Include(o => o.ServisKayit)
                    .ThenInclude(s => s.Musteri)
                    .Include(o => o.ServisKayit)
                    .ThenInclude(s => s.Cihaz)
                    .OrderByDescending(o => o.OdemeTarihi)
                    .Select(o => new
                    {
                        o.OdemeID,
                        ServisNo = o.ServisID,
                        MusteriAdi = o.ServisKayit.Musteri.Ad + " " + o.ServisKayit.Musteri.Soyad,
                        Cihaz = o.ServisKayit.Cihaz.Marka + " " + o.ServisKayit.Cihaz.Model,
                        OdemeMiktari = o.OdemeMiktari.ToString("N2") + " ?",
                        o.OdemeTuru,
                        OdemeTarihi = o.OdemeTarihi.ToString("dd.MM.yyyy HH:mm"),
                        o.Aciklama
                    })
                    .ToList();

                dgvOdemeler.DataSource = odemeler;

                // Özet bilgilerini güncelle
                UpdateOzetBilgileri();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ödeme listesi yüklenirken hata oluştu: {ex.Message}",
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateOzetBilgileri()
        {
            try
            {
                var lblToplamOdeme = this.Controls.Find("lblToplamOdeme", true).FirstOrDefault() as Label;
                var lblOdemeSayisi = this.Controls.Find("lblOdemeSayisi", true).FirstOrDefault() as Label;
                var lblBugunkuOdeme = this.Controls.Find("lblBugunkuOdeme", true).FirstOrDefault() as Label;

                if (lblToplamOdeme != null && lblOdemeSayisi != null && lblBugunkuOdeme != null)
                {
                    var toplamOdeme = db.Odemeler.Sum(o => (decimal?)o.OdemeMiktari) ?? 0;
                    var odemeSayisi = db.Odemeler.Count();
                    var bugun = DateTime.Today;
                    var bugunkuOdeme = db.Odemeler
                        .Where(o => o.OdemeTarihi.Date == bugun)
                        .Sum(o => (decimal?)o.OdemeMiktari) ?? 0;

                    lblToplamOdeme.Text = $"Toplam Ödeme: {toplamOdeme:N2} ₺";
                    lblOdemeSayisi.Text = $"Ödeme Sayısı: {odemeSayisi}";
                    lblBugunkuOdeme.Text = $"Bugünkü Ödemeler: {bugunkuOdeme:N2} ₺";
                }
            }
            catch (Exception ex)
            {
                // Sessizce hata yakala
            }
        }

        private void BtnEkle_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbServis.SelectedValue == null)
                {
                    MessageBox.Show("Lütfen bir servis kaydı seçin!", "Uyarı",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (nudOdemeMiktari.Value <= 0)
                {
                    MessageBox.Show("Lütfen geçerli bir ödeme miktarı girin!", "Uyarı",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (cmbOdemeTuru.SelectedItem == null)
                {
                    MessageBox.Show("Lütfen ödeme türünü seçin!", "Uyarı",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var odeme = new Odeme
                {
                    ServisID = (int)cmbServis.SelectedValue,
                    OdemeMiktari = nudOdemeMiktari.Value,
                    OdemeTuru = cmbOdemeTuru.Text,
                    Aciklama = txtAciklama.Text.Trim(),
                    OdemeTarihi = DateTime.Now
                };

                db.Odemeler.Add(odeme);
                db.SaveChanges();
                
                // Diğer formlara bildirim gönder
                DataChangedEventManager.OnOdemeDataChanged();
                
                LoadOdemeler();
                TemizleFormu();
                MessageBox.Show("Ödeme başarıyla kaydedildi.", "Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ödeme kaydedilirken hata oluştu: {ex.Message}",
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnSil_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvOdemeler.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Lütfen silinecek ödemeyi seçin!", "Uyarı",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (MessageBox.Show("Seçili ödemeyi silmek istediğinize emin misiniz?", "Onay",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    var odemeId = (int)dgvOdemeler.SelectedRows[0].Cells["OdemeID"].Value;
                    var odeme = db.Odemeler.Find(odemeId);

                    if (odeme != null)
                    {
                        db.Odemeler.Remove(odeme);
                        db.SaveChanges();
                        
                        // Diğer formlara bildirim gönder
                        DataChangedEventManager.OnOdemeDataChanged();
                        
                        LoadOdemeler();
                        TemizleFormu();
                        MessageBox.Show("Ödeme başarıyla silindi.", "Bilgi",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ödeme silinirken hata oluştu: {ex.Message}",
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CmbServis_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (cmbServis.SelectedValue != null && cmbServis.SelectedValue is int)
                {
                    var servisId = (int)cmbServis.SelectedValue;
                    var servis = db.ServisKayitlari.Find(servisId);
                    
                    if (servis != null)
                    {
                        // Servis toplam tutarını göster
                        nudOdemeMiktari.Value = servis.ToplamTutar;
                        
                        // Varsa daha önce yapılan ödemeleri hesapla
                        var toplamOdenen = db.Odemeler
                            .Where(o => o.ServisID == servisId)
                            .Sum(o => (decimal?)o.OdemeMiktari) ?? 0;
                        
                        var kalanTutar = servis.ToplamTutar - toplamOdenen;
                        
                        // Kalan tutarı göster
                        if (kalanTutar > 0)
                        {
                            nudOdemeMiktari.Value = kalanTutar;
                            
                            if (toplamOdenen > 0)
                            {
                                txtAciklama.Text = $"Toplam Tutar: {servis.ToplamTutar:N2} ₺\n" +
                                                  $"Ödenen: {toplamOdenen:N2} ₺\n" +
                                                  $"Kalan: {kalanTutar:N2} ₺";
                            }
                        }
                        else if (kalanTutar == 0 && toplamOdenen > 0)
                        {
                            MessageBox.Show("Bu servis için tüm ödemeler tamamlanmıştır.", 
                                "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            nudOdemeMiktari.Value = 0;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Hata sessizce yakalanır
            }
        }

        private void DgvOdemeler_SelectionChanged(object sender, EventArgs e)
        {
            // Seçili ödemeyi göster (şimdilik boş, gelecekte detay gösterilebilir)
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
