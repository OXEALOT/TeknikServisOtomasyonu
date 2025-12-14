using System;
using System.Windows.Forms;
using System.Linq;
using WinFormsApp1.Models;
using System.Drawing;
using WinFormsApp1.Helpers;
using Microsoft.EntityFrameworkCore;

namespace WinFormsApp1
{
    public partial class MusteriForm : Form
    {
        private TeknikServisContext db = new TeknikServisContext();
        private DataGridView dgvMusteriler;
        private TextBox txtAd, txtSoyad, txtTelefon, txtEmail, txtAdres, txtSehir;

        public MusteriForm()
        {
            InitializeMusteriForm();
            
            // Event'e abone ol
            DataChangedEventManager.MusteriDataChanged += OnMusteriDataChanged;
            this.FormClosed += (s, e) => DataChangedEventManager.MusteriDataChanged -= OnMusteriDataChanged;
        }

        private void OnMusteriDataChanged(object sender, EventArgs e)
        {
            // Baþka bir form müþteri verisini deðiþtirdiðinde bu form da güncellenir
            LoadMusteriler();
        }

        private void InitializeMusteriForm()
        {
            this.Text = "Müþteri Yönetimi";
            this.Size = new Size(1100, 700);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.None;
            this.BackColor = Color.White;
            this.Padding = new Padding(20);

            var lblBaslik = new Label
            {
                Text = "Müþteri Yönetimi",
                Font = new Font("Segoe UI", 16, FontStyle.Regular),
                AutoSize = true,
                Location = new Point(20, 20)
            };

            // Müþteri bilgi giriþi için kontroller
            var grpMusteri = new GroupBox
            {
                Text = "Müþteri Bilgileri",
                Location = new Point(20, 70),
                Size = new Size(350, 570),
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };

            var lblAd = CreateLabel("Ad:", 30);
            txtAd = new TextBox
            {
                Location = new Point(120, 30),
                Size = new Size(210, 25),
                Font = new Font("Segoe UI", 10)
            };

            var lblSoyad = CreateLabel("Soyad:", 70);
            txtSoyad = new TextBox
            {
                Location = new Point(120, 70),
                Size = new Size(210, 25),
                Font = new Font("Segoe UI", 10)
            };

            var lblTelefon = CreateLabel("Telefon:", 110);
            txtTelefon = new TextBox
            {
                Location = new Point(120, 110),
                Size = new Size(210, 25),
                Font = new Font("Segoe UI", 10)
            };

            var lblEmail = CreateLabel("E-posta:", 150);
            txtEmail = new TextBox
            {
                Location = new Point(120, 150),
                Size = new Size(210, 25),
                Font = new Font("Segoe UI", 10)
            };

            var lblAdres = CreateLabel("Adres:", 190);
            txtAdres = new TextBox
            {
                Location = new Point(120, 190),
                Size = new Size(210, 80),
                Font = new Font("Segoe UI", 10),
                Multiline = true
            };

            var lblSehir = CreateLabel("Þehir:", 280);
            txtSehir = new TextBox
            {
                Location = new Point(120, 280),
                Size = new Size(210, 25),
                Font = new Font("Segoe UI", 10)
            };

            // Butonlar
            var btnEkle = new Button
            {
                Text = "Ekle",
                Location = new Point(20, 330),
                Size = new Size(100, 35),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(52, 73, 94),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10),
                Cursor = Cursors.Hand
            };
            btnEkle.FlatAppearance.BorderSize = 0;
            btnEkle.Click += BtnEkle_Click;

            var btnGuncelle = new Button
            {
                Text = "Güncelle",
                Location = new Point(130, 330),
                Size = new Size(100, 35),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(52, 73, 94),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10),
                Cursor = Cursors.Hand
            };
            btnGuncelle.FlatAppearance.BorderSize = 0;
            btnGuncelle.Click += BtnGuncelle_Click;

            var btnSil = new Button
            {
                Text = "Sil",
                Location = new Point(240, 330),
                Size = new Size(90, 35),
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
                Location = new Point(20, 375),
                Size = new Size(310, 35),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(108, 117, 125),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10),
                Cursor = Cursors.Hand
            };
            btnTemizle.FlatAppearance.BorderSize = 0;
            btnTemizle.Click += (s, e) => TemizleFormu();

            // DataGridView
            dgvMusteriler = new DataGridView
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
                Font = new Font("Segoe UI", 10)
            };
            dgvMusteriler.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvMusteriler.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(52, 73, 94);
            dgvMusteriler.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvMusteriler.ColumnHeadersHeight = 40;
            dgvMusteriler.SelectionChanged += DgvMusteriler_SelectionChanged;

            // Kontrolleri gruba ekle
            grpMusteri.Controls.AddRange(new Control[]
            {
                lblAd, txtAd,
                lblSoyad, txtSoyad,
                lblTelefon, txtTelefon,
                lblEmail, txtEmail,
                lblAdres, txtAdres,
                lblSehir, txtSehir,
                btnEkle, btnGuncelle, btnSil, btnTemizle
            });

            // Kontrolleri forma ekle
            this.Controls.AddRange(new Control[] { lblBaslik, grpMusteri, dgvMusteriler });

            // Müþterileri yükle
            LoadMusteriler();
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
            txtAd.Clear();
            txtSoyad.Clear();
            txtTelefon.Clear();
            txtEmail.Clear();
            txtAdres.Clear();
            txtSehir.Clear();
            dgvMusteriler.ClearSelection();
        }

        private void LoadMusteriler()
        {
            try
            {
                var musteriler = db.Musteriler
                    .OrderByDescending(m => m.KayitTarihi)
                    .ToList();
                dgvMusteriler.DataSource = musteriler;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Müþteri listesi yüklenirken hata oluþtu: {ex.Message}", "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnEkle_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtAd.Text) ||
                    string.IsNullOrWhiteSpace(txtSoyad.Text) ||
                    string.IsNullOrWhiteSpace(txtTelefon.Text))
                {
                    MessageBox.Show("Lütfen gerekli alanlarý doldurun (Ad, Soyad, Telefon)!", "Uyarý",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var musteri = new Musteri
                {
                    Ad = txtAd.Text.Trim(),
                    Soyad = txtSoyad.Text.Trim(),
                    Telefon = txtTelefon.Text.Trim(),
                    Email = txtEmail.Text.Trim(),
                    Adres = txtAdres.Text.Trim(),                    Sehir = txtSehir.Text.Trim(),
                    Notlar = string.Empty,
                    KayitTarihi = DateTime.Now
                };

                db.Musteriler.Add(musteri);
                db.SaveChanges();
                
                // Diðer formlara bildirim gönder
                DataChangedEventManager.OnMusteriDataChanged();
                
                LoadMusteriler();
                TemizleFormu();
                MessageBox.Show("Müþteri baþarýyla eklendi.", "Bilgi", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Müþteri eklenirken hata oluþtu: {ex.Message}\n\nDetay: {ex.InnerException?.Message}", 
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnGuncelle_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvMusteriler.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Lütfen güncellenecek müþteriyi seçin!", "Uyarý",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtAd.Text) ||
                    string.IsNullOrWhiteSpace(txtSoyad.Text) ||
                    string.IsNullOrWhiteSpace(txtTelefon.Text))
                {
                    MessageBox.Show("Lütfen gerekli alanlarý doldurun (Ad, Soyad, Telefon)!", "Uyarý",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var musteriId = (int)dgvMusteriler.SelectedRows[0].Cells["MusteriID"].Value;
                var musteri = db.Musteriler.Find(musteriId);

                if (musteri != null)
                {
                    musteri.Ad = txtAd.Text.Trim();
                    musteri.Soyad = txtSoyad.Text.Trim();
                    musteri.Telefon = txtTelefon.Text.Trim();
                    musteri.Email = txtEmail.Text.Trim();
                    musteri.Adres = txtAdres.Text.Trim();
                    musteri.Sehir = txtSehir.Text.Trim();

                    db.SaveChanges();
                    
                    // Diðer formlara bildirim gönder
                    DataChangedEventManager.OnMusteriDataChanged();
                    
                    LoadMusteriler();
                    TemizleFormu();
                    MessageBox.Show("Müþteri baþarýyla güncellendi.", "Bilgi",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Müþteri güncellenirken hata oluþtu: {ex.Message}", "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnSil_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvMusteriler.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Lütfen silinecek müþteriyi seçin!", "Uyarý",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var musteriId = (int)dgvMusteriler.SelectedRows[0].Cells["MusteriID"].Value;
                var musteri = db.Musteriler
                    .Include(m => m.Cihazlar)
                    .Include(m => m.Randevular)
                    .FirstOrDefault(m => m.MusteriID == musteriId);

                if (musteri == null)
                {
                    MessageBox.Show("Müþteri bulunamadý!", "Hata",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Ýliþkili kayýtlarý kontrol et
                var cihazSayisi = musteri.Cihazlar?.Count ?? 0;
                var randevuSayisi = musteri.Randevular?.Count ?? 0;
                var servisKayitSayisi = db.ServisKayitlari.Count(s => s.MusteriID == musteriId);

                string uyariMesaji = $"'{musteri.Ad} {musteri.Soyad}' adlý müþteriyi silmek istediðinize emin misiniz?";

                if (cihazSayisi > 0 || randevuSayisi > 0 || servisKayitSayisi > 0)
                {
                    uyariMesaji += "\n\n?? DÝKKAT: Bu müþteriye ait aþaðýdaki kayýtlar da silinecektir:";
                    if (cihazSayisi > 0)
                        uyariMesaji += $"\n• {cihazSayisi} adet cihaz kaydý";
                    if (randevuSayisi > 0)
                        uyariMesaji += $"\n• {randevuSayisi} adet randevu kaydý";
                    if (servisKayitSayisi > 0)
                        uyariMesaji += $"\n• {servisKayitSayisi} adet servis kaydý";
                    uyariMesaji += "\n\nBu iþlem geri alýnamaz!";
                }

                if (MessageBox.Show(uyariMesaji, "Silme Onayý",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    // Önce servis kayýtlarýný sil (cascade delete olmadýðý için manuel)
                    var servisKayitlari = db.ServisKayitlari.Where(s => s.MusteriID == musteriId).ToList();
                    foreach (var servis in servisKayitlari)
                    {
                        // Kullanýlan parçalarý sil
                        var kullanilanParcalar = db.KullanilanParcalar.Where(k => k.ServisID == servis.ServisID).ToList();
                        db.KullanilanParcalar.RemoveRange(kullanilanParcalar);
                        
                        // Ödemeleri sil (cascade delete ile otomatik silinecek ama güvenlik için)
                        var odemeler = db.Odemeler.Where(o => o.ServisID == servis.ServisID).ToList();
                        db.Odemeler.RemoveRange(odemeler);
                    }
                    db.ServisKayitlari.RemoveRange(servisKayitlari);

                    // Müþteriyi sil (cihazlar ve randevular cascade delete ile silinecek)
                    db.Musteriler.Remove(musteri);
                    db.SaveChanges();
                    
                    // Diðer formlara bildirim gönder
                    DataChangedEventManager.OnMusteriDataChanged();
                    
                    LoadMusteriler();
                    TemizleFormu();
                    MessageBox.Show("Müþteri ve iliþkili tüm kayýtlar baþarýyla silindi.", "Bilgi",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Müþteri silinirken hata oluþtu: {ex.Message}\n\nDetay: {ex.InnerException?.Message}", 
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvMusteriler_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvMusteriler.SelectedRows.Count > 0)
            {
                var musteri = dgvMusteriler.SelectedRows[0].DataBoundItem as Musteri;
                if (musteri != null)
                {
                    txtAd.Text = musteri.Ad;
                    txtSoyad.Text = musteri.Soyad;
                    txtTelefon.Text = musteri.Telefon;
                    txtEmail.Text = musteri.Email;
                    txtAdres.Text = musteri.Adres;
                    txtSehir.Text = musteri.Sehir;
                }
            }
        }
    }
}
