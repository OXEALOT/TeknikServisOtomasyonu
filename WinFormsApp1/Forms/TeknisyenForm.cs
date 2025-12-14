using System;
using System.Windows.Forms;
using System.Linq;
using WinFormsApp1.Models;
using System.Drawing;
using WinFormsApp1.Helpers;

namespace WinFormsApp1
{
    public class TeknisyenForm : Form
    {
        private TeknikServisContext db = new TeknikServisContext();
        private DataGridView dgvTeknisyenler;
        private TextBox txtAd, txtSoyad, txtTelefon, txtEmail, txtKullaniciAdi, txtSifre;
        private CheckBox chkAktif;

        public TeknisyenForm()
        {
            InitializeTeknisyenForm();
            
            // Event'e abone ol
            DataChangedEventManager.TeknisyenDataChanged += OnTeknisyenDataChanged;
            this.FormClosed += (s, e) => DataChangedEventManager.TeknisyenDataChanged -= OnTeknisyenDataChanged;
        }

        private void OnTeknisyenDataChanged(object sender, EventArgs e)
        {
            LoadTeknisyenler();
        }

        private void InitializeTeknisyenForm()
        {
            this.Text = "Teknisyen Yönetimi";
            this.Size = new Size(1100, 700);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.None;
            this.BackColor = Color.White;
            this.Padding = new Padding(20);

            var lblBaslik = new Label
            {
                Text = "Teknisyen Yönetimi",
                Font = new Font("Segoe UI", 16, FontStyle.Regular),
                AutoSize = true,
                Location = new Point(20, 20)
            };

            // Teknisyen bilgi giriþi için kontroller
            var grpTeknisyen = new GroupBox
            {
                Text = "Teknisyen Bilgileri",
                Location = new Point(20, 70),
                Size = new Size(350, 570),
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };

            var lblAd = CreateLabel("Ad:", 30);
            txtAd = new TextBox
            {
                Location = new Point(130, 30),
                Size = new Size(200, 25),
                Font = new Font("Segoe UI", 10)
            };

            var lblSoyad = CreateLabel("Soyad:", 70);
            txtSoyad = new TextBox
            {
                Location = new Point(130, 70),
                Size = new Size(200, 25),
                Font = new Font("Segoe UI", 10)
            };

            var lblTelefon = CreateLabel("Telefon:", 110);
            txtTelefon = new TextBox
            {
                Location = new Point(130, 110),
                Size = new Size(200, 25),
                Font = new Font("Segoe UI", 10)
            };

            var lblEmail = CreateLabel("Email:", 150);
            txtEmail = new TextBox
            {
                Location = new Point(130, 150),
                Size = new Size(200, 25),
                Font = new Font("Segoe UI", 10)
            };

            var lblKullaniciAdi = CreateLabel("Kullanýcý Adý:", 190);
            txtKullaniciAdi = new TextBox
            {
                Location = new Point(130, 190),
                Size = new Size(200, 25),
                Font = new Font("Segoe UI", 10)
            };

            var lblSifre = CreateLabel("Þifre:", 230);
            txtSifre = new TextBox
            {
                Location = new Point(130, 230),
                Size = new Size(200, 25),
                Font = new Font("Segoe UI", 10),
                PasswordChar = '*'
            };

            chkAktif = new CheckBox
            {
                Text = "Aktif",
                Location = new Point(130, 270),
                Checked = true,
                Font = new Font("Segoe UI", 10)
            };

            // Butonlar
            var btnEkle = new Button
            {
                Text = "Ekle",
                Location = new Point(20, 320),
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
                Location = new Point(130, 320),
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
                Location = new Point(240, 320),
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
                Location = new Point(20, 365),
                Size = new Size(310, 35),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(108, 117, 125),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10),
                Cursor = Cursors.Hand
            };
            btnTemizle.FlatAppearance.BorderSize = 0;
            btnTemizle.Click += (s, e) => TemizleFormu();

            // Bilgi notu
            var lblBilgi = new Label
            {
                Text = "* Teknisyenler servis iþlemlerinde görevlendirilebilir.\n* Kullanýcý adý ve þifre ile sisteme giriþ yapabilirler.",
                Font = new Font("Segoe UI", 9, FontStyle.Italic),
                ForeColor = Color.Gray,
                Location = new Point(20, 420),
                Size = new Size(310, 60)
            };

            // Ýstatistik paneli
            var pnlIstatistik = new Panel
            {
                Location = new Point(20, 490),
                Size = new Size(310, 70),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.FromArgb(248, 249, 250)
            };

            var lblIstatistikBaslik = new Label
            {
                Text = "Ýstatistikler",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Location = new Point(10, 10),
                AutoSize = true
            };

            var lblToplamTeknisyen = new Label
            {
                Text = "Toplam Teknisyen: 0",
                Font = new Font("Segoe UI", 9),
                Location = new Point(10, 35),
                AutoSize = true,
                Name = "lblToplamTeknisyen"
            };

            pnlIstatistik.Controls.AddRange(new Control[] { lblIstatistikBaslik, lblToplamTeknisyen });

            // DataGridView
            dgvTeknisyenler = new DataGridView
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
            dgvTeknisyenler.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvTeknisyenler.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(52, 73, 94);
            dgvTeknisyenler.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvTeknisyenler.ColumnHeadersHeight = 40;
            dgvTeknisyenler.SelectionChanged += DgvTeknisyenler_SelectionChanged;

            // Kontrolleri gruba ekle
            grpTeknisyen.Controls.AddRange(new Control[]
            {
                lblAd, txtAd,
                lblSoyad, txtSoyad,
                lblTelefon, txtTelefon,
                lblEmail, txtEmail,
                lblKullaniciAdi, txtKullaniciAdi,
                lblSifre, txtSifre,
                chkAktif,
                btnEkle, btnGuncelle, btnSil, btnTemizle,
                lblBilgi,
                pnlIstatistik
            });

            // Kontrolleri forma ekle
            this.Controls.AddRange(new Control[] { lblBaslik, grpTeknisyen, dgvTeknisyenler });

            // Teknisyenleri yükle
            LoadTeknisyenler();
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
            txtKullaniciAdi.Clear();
            txtSifre.Clear();
            chkAktif.Checked = true;
            dgvTeknisyenler.ClearSelection();
        }

        private void LoadTeknisyenler()
        {
            try
            {
                var teknisyenler = db.Personel
                    .Where(p => p.Pozisyon == "Teknisyen")
                    .OrderBy(p => p.Ad)
                    .ThenBy(p => p.Soyad)
                    .Select(p => new
                    {
                        p.PersonelID,
                        p.Ad,
                        p.Soyad,
                        p.Telefon,
                        p.Email,
                        p.KullaniciAdi,
                        Durum = p.AktifMi ? "Aktif" : "Pasif",
                        KayitTarihi = p.KayitTarihi.ToString("dd.MM.yyyy")
                    })
                    .ToList();

                dgvTeknisyenler.DataSource = teknisyenler;

                // Durum kolonunu renklendir
                if (dgvTeknisyenler.Columns["Durum"] != null)
                {
                    foreach (DataGridViewRow row in dgvTeknisyenler.Rows)
                    {
                        var durumCell = row.Cells["Durum"];
                        if (durumCell.Value.ToString() == "Aktif")
                        {
                            durumCell.Style.BackColor = Color.FromArgb(187, 247, 208);
                            durumCell.Style.ForeColor = Color.FromArgb(21, 128, 61);
                            durumCell.Style.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                        }
                        else
                        {
                            durumCell.Style.BackColor = Color.FromArgb(254, 202, 202);
                            durumCell.Style.ForeColor = Color.FromArgb(185, 28, 28);
                            durumCell.Style.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                        }
                    }
                }

                // Ýstatistikleri güncelle
                UpdateIstatistikler();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Teknisyen listesi yüklenirken hata oluþtu: {ex.Message}",
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateIstatistikler()
        {
            try
            {
                var lblToplamTeknisyen = this.Controls.Find("lblToplamTeknisyen", true).FirstOrDefault() as Label;
                if (lblToplamTeknisyen != null)
                {
                    var aktifSayisi = db.Personel.Count(p => p.Pozisyon == "Teknisyen" && p.AktifMi);
                    var toplamSayisi = db.Personel.Count(p => p.Pozisyon == "Teknisyen");
                    lblToplamTeknisyen.Text = $"Toplam: {toplamSayisi} | Aktif: {aktifSayisi}";
                }
            }
            catch { }
        }

        private void BtnEkle_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtAd.Text) ||
                    string.IsNullOrWhiteSpace(txtSoyad.Text) ||
                    string.IsNullOrWhiteSpace(txtKullaniciAdi.Text) ||
                    string.IsNullOrWhiteSpace(txtSifre.Text))
                {
                    MessageBox.Show("Lütfen gerekli alanlarý doldurun (Ad, Soyad, Kullanýcý Adý, Þifre)!", 
                        "Uyarý", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Kullanýcý adý kontrolü
                if (db.Personel.Any(p => p.KullaniciAdi == txtKullaniciAdi.Text.Trim()))
                {
                    MessageBox.Show("Bu kullanýcý adý zaten kullanýlýyor!", 
                        "Uyarý", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var teknisyen = new Personel
                {
                    Ad = txtAd.Text.Trim(),
                    Soyad = txtSoyad.Text.Trim(),
                    Telefon = txtTelefon.Text.Trim(),
                    Email = txtEmail.Text.Trim(),
                    Pozisyon = "Teknisyen",
                    KullaniciAdi = txtKullaniciAdi.Text.Trim(),
                    Sifre = txtSifre.Text,
                    AktifMi = chkAktif.Checked,
                    KayitTarihi = DateTime.Now
                };

                db.Personel.Add(teknisyen);
                db.SaveChanges();
                
                // Diðer formlara bildirim gönder
                DataChangedEventManager.OnTeknisyenDataChanged();
                
                LoadTeknisyenler();
                TemizleFormu();
                MessageBox.Show("Teknisyen baþarýyla eklendi.", "Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Teknisyen eklenirken hata oluþtu: {ex.Message}\n\nDetay: {ex.InnerException?.Message}",
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnGuncelle_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvTeknisyenler.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Lütfen güncellenecek teknisyeni seçin!", "Uyarý",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtAd.Text) ||
                    string.IsNullOrWhiteSpace(txtSoyad.Text) ||
                    string.IsNullOrWhiteSpace(txtKullaniciAdi.Text))
                {
                    MessageBox.Show("Lütfen gerekli alanlarý doldurun (Ad, Soyad, Kullanýcý Adý)!",
                        "Uyarý", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var personelId = (int)dgvTeknisyenler.SelectedRows[0].Cells["PersonelID"].Value;
                var teknisyen = db.Personel.Find(personelId);

                if (teknisyen != null)
                {
                    // Kullanýcý adý kontrolü (kendisi hariç)
                    if (db.Personel.Any(p => p.KullaniciAdi == txtKullaniciAdi.Text.Trim() && p.PersonelID != personelId))
                    {
                        MessageBox.Show("Bu kullanýcý adý zaten kullanýlýyor!",
                            "Uyarý", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    teknisyen.Ad = txtAd.Text.Trim();
                    teknisyen.Soyad = txtSoyad.Text.Trim();
                    teknisyen.Telefon = txtTelefon.Text.Trim();
                    teknisyen.Email = txtEmail.Text.Trim();
                    teknisyen.KullaniciAdi = txtKullaniciAdi.Text.Trim();
                    if (!string.IsNullOrWhiteSpace(txtSifre.Text))
                        teknisyen.Sifre = txtSifre.Text;
                    teknisyen.AktifMi = chkAktif.Checked;

                    db.SaveChanges();
                    
                    // Diðer formlara bildirim gönder
                    DataChangedEventManager.OnTeknisyenDataChanged();
                    
                    LoadTeknisyenler();
                    TemizleFormu();
                    MessageBox.Show("Teknisyen baþarýyla güncellendi.", "Bilgi",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Teknisyen güncellenirken hata oluþtu: {ex.Message}",
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnSil_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvTeknisyenler.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Lütfen silinecek teknisyeni seçin!", "Uyarý",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var personelId = (int)dgvTeknisyenler.SelectedRows[0].Cells["PersonelID"].Value;
                
                // Teknisyenin servis kaydý var mý kontrol et
                var servisSayisi = db.ServisKayitlari.Count(s => s.PersonelID == personelId);
                if (servisSayisi > 0)
                {
                    MessageBox.Show($"Bu teknisyenin {servisSayisi} adet servis kaydý bulunmaktadýr.\nSilinemiyor, sadece pasif yapabilirsiniz!",
                        "Uyarý", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (MessageBox.Show("Seçili teknisyeni silmek istediðinize emin misiniz?", "Onay",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    var teknisyen = db.Personel.Find(personelId);

                    if (teknisyen != null)
                    {
                        db.Personel.Remove(teknisyen);
                        db.SaveChanges();
                        
                        // Diðer formlara bildirim gönder
                        DataChangedEventManager.OnTeknisyenDataChanged();
                        
                        LoadTeknisyenler();
                        TemizleFormu();
                        MessageBox.Show("Teknisyen baþarýyla silindi.", "Bilgi",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Teknisyen silinirken hata oluþtu: {ex.Message}",
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvTeknisyenler_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvTeknisyenler.SelectedRows.Count > 0)
            {
                var personelId = (int)dgvTeknisyenler.SelectedRows[0].Cells["PersonelID"].Value;
                var teknisyen = db.Personel.Find(personelId);

                if (teknisyen != null)
                {
                    txtAd.Text = teknisyen.Ad;
                    txtSoyad.Text = teknisyen.Soyad;
                    txtTelefon.Text = teknisyen.Telefon;
                    txtEmail.Text = teknisyen.Email;
                    txtKullaniciAdi.Text = teknisyen.KullaniciAdi;
                    chkAktif.Checked = teknisyen.AktifMi;
                    txtSifre.Text = ""; // Güvenlik için þifreyi gösterme
                }
            }
        }
    }
}
