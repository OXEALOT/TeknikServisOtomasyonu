using System;
using System.Windows.Forms;
using System.Drawing;
using System.Linq;
using WinFormsApp1.Models;
using Microsoft.EntityFrameworkCore;
using WinFormsApp1.Helpers;

namespace WinFormsApp1
{
    public class ServisKayitForm : Form
    {
        private TeknikServisContext db = new TeknikServisContext();
        private ComboBox cmbMusteri, cmbCihaz, cmbTeknisyen, cmbDurum;
        private TextBox txtArizaTanimi, txtYapilanIslem;
        private NumericUpDown nudTutar;

        public ServisKayitForm()
        {
            InitializeServisKayitForm();
        }

        private void InitializeServisKayitForm()
        {
            this.Text = "Yeni Servis Kaydý";
            this.Size = new Size(650, 750);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.None;
            this.BackColor = Color.White;
            this.Padding = new Padding(20);

            var lblBaslik = new Label
            {
                Text = "Yeni Servis Kaydý",
                Font = new Font("Segoe UI", 16, FontStyle.Regular),
                AutoSize = true,
                Location = new Point(20, 20)
            };

            // Ana panel - GroupBox
            var grpServis = new GroupBox
            {
                Text = "Servis Bilgileri",
                Location = new Point(20, 70),
                Size = new Size(590, 600),
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };

            // Müþteri seçimi
            var lblMusteri = CreateLabel("Müþteri:", 30);
            cmbMusteri = new ComboBox
            {
                Location = new Point(150, 30),
                Size = new Size(400, 25),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 10)
            };

            // Cihaz seçimi
            var lblCihaz = CreateLabel("Cihaz:", 70);
            cmbCihaz = new ComboBox
            {
                Location = new Point(150, 70),
                Size = new Size(400, 25),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 10)
            };

            // Teknisyen seçimi
            var lblTeknisyen = CreateLabel("Teknisyen:", 110);
            cmbTeknisyen = new ComboBox
            {
                Location = new Point(150, 110),
                Size = new Size(400, 25),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 10)
            };

            // Arýza tanýmý
            var lblArizaTanimi = CreateLabel("Arýza Tanýmý:", 150);
            txtArizaTanimi = new TextBox
            {
                Location = new Point(150, 150),
                Size = new Size(400, 100),
                Multiline = true,
                Font = new Font("Segoe UI", 10),
                ScrollBars = ScrollBars.Vertical
            };

            // Yapýlan iþlem
            var lblYapilanIslem = CreateLabel("Yapýlan Ýþlem:", 260);
            txtYapilanIslem = new TextBox
            {
                Location = new Point(150, 260),
                Size = new Size(400, 100),
                Multiline = true,
                Font = new Font("Segoe UI", 10),
                ScrollBars = ScrollBars.Vertical
            };

            // Durum
            var lblDurum = CreateLabel("Durum:", 370);
            cmbDurum = new ComboBox
            {
                Location = new Point(150, 370),
                Size = new Size(200, 25),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 10)
            };
            cmbDurum.Items.AddRange(new object[] { "Beklemede", "Ýþlemde", "Tamamlandý", "Ýptal" });
            cmbDurum.SelectedIndex = 0; // Varsayýlan: Beklemede

            // Tutar
            var lblTutar = CreateLabel("Tutar (?):", 410);
            nudTutar = new NumericUpDown
            {
                Location = new Point(150, 410),
                Size = new Size(200, 25),
                Font = new Font("Segoe UI", 10),
                Maximum = 1000000,
                DecimalPlaces = 2,
                ThousandsSeparator = true
            };

            // Kaydet butonu
            var btnKaydet = new Button
            {
                Text = "Kaydet",
                Size = new Size(150, 40),
                Location = new Point(400, 470),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(40, 167, 69),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnKaydet.FlatAppearance.BorderSize = 0;
            btnKaydet.Click += BtnKaydet_Click;

            // Ýptal butonu
            var btnIptal = new Button
            {
                Text = "Ýptal",
                Size = new Size(150, 40),
                Location = new Point(240, 470),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(108, 117, 125),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10),
                Cursor = Cursors.Hand
            };
            btnIptal.FlatAppearance.BorderSize = 0;
            btnIptal.Click += (s, e) => this.Close();

            // Bilgi notu
            var lblBilgi = new Label
            {
                Text = "* Müþteri, Cihaz, Teknisyen ve Arýza Tanýmý alanlarý zorunludur.",
                Font = new Font("Segoe UI", 9, FontStyle.Italic),
                ForeColor = Color.Gray,
                Location = new Point(20, 530),
                AutoSize = true
            };

            // Kontrolleri gruba ekle
            grpServis.Controls.AddRange(new Control[] {
                lblMusteri, cmbMusteri,
                lblCihaz, cmbCihaz,
                lblTeknisyen, cmbTeknisyen,
                lblArizaTanimi, txtArizaTanimi,
                lblYapilanIslem, txtYapilanIslem,
                lblDurum, cmbDurum,
                lblTutar, nudTutar,
                btnKaydet, btnIptal,
                lblBilgi
            });

            // Kontrolleri forma ekle
            this.Controls.AddRange(new Control[] { lblBaslik, grpServis });

            LoadComboBoxes();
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

        private void LoadComboBoxes()
        {
            try
            {
                // Müþterileri yükle
                var musteriler = db.Musteriler
                    .OrderBy(m => m.Ad)
                    .ThenBy(m => m.Soyad)
                    .Select(m => new { m.MusteriID, AdSoyad = m.Ad + " " + m.Soyad })
                    .ToList();

                if (musteriler.Count == 0)
                {
                    MessageBox.Show("Henüz kayýtlý müþteri bulunmamaktadýr.\nÖnce müþteri ekleyiniz.",
                        "Uyarý", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    this.Close();
                    return;
                }

                cmbMusteri.DataSource = musteriler;
                cmbMusteri.DisplayMember = "AdSoyad";
                cmbMusteri.ValueMember = "MusteriID";

                // Müþteri seçildiðinde cihazlarý yükle
                cmbMusteri.SelectedIndexChanged += (s, e) =>
                {
                    if (cmbMusteri.SelectedValue != null && cmbMusteri.SelectedValue is int)
                    {
                        var musteriId = (int)cmbMusteri.SelectedValue;
                        var cihazlar = db.Cihazlar
                            .Where(c => c.MusteriID == musteriId)
                            .Select(c => new { 
                                c.CihazID, 
                                Bilgi = c.CihazTipi + " - " + c.Marka + " " + c.Model + 
                                        (string.IsNullOrEmpty(c.SeriNo) ? "" : " (S/N: " + c.SeriNo + ")")
                            })
                            .ToList();

                        if (cihazlar.Count == 0)
                        {
                            cmbCihaz.DataSource = null;
                            MessageBox.Show("Seçili müþteriye ait cihaz bulunamadý.",
                                "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            cmbCihaz.DataSource = cihazlar;
                            cmbCihaz.DisplayMember = "Bilgi";
                            cmbCihaz.ValueMember = "CihazID";
                        }
                    }
                };

                // Cihaz seçildiðinde ayný gün servis kontrolü
                cmbCihaz.SelectedIndexChanged += CmbCihaz_SelectedIndexChanged;

                // Teknisyenleri yükle
                var teknisyenler = db.Personel
                    .Where(p => p.Pozisyon == "Teknisyen" && p.AktifMi)
                    .OrderBy(p => p.Ad)
                    .Select(p => new { p.PersonelID, AdSoyad = p.Ad + " " + p.Soyad })
                    .ToList();

                if (teknisyenler.Count == 0)
                {
                    MessageBox.Show("Aktif teknisyen bulunamadý.",
                        "Uyarý", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

                cmbTeknisyen.DataSource = teknisyenler;
                cmbTeknisyen.DisplayMember = "AdSoyad";
                cmbTeknisyen.ValueMember = "PersonelID";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Veriler yüklenirken hata oluþtu: {ex.Message}",
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CmbCihaz_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (cmbMusteri.SelectedValue != null && cmbCihaz.SelectedValue != null &&
                    cmbMusteri.SelectedValue is int && cmbCihaz.SelectedValue is int)
                {
                    var musteriId = (int)cmbMusteri.SelectedValue;
                    var cihazId = (int)cmbCihaz.SelectedValue;
                    var bugun = DateTime.Today;
                    
                    // Bugün için servis sayýsýný kontrol et
                    var bugunkuServisSayisi = db.ServisKayitlari
                        .Count(s => s.MusteriID == musteriId && 
                                   s.CihazID == cihazId && 
                                   s.GirisTarihi.Date == bugun &&
                                   s.Durum != "Ýptal");
                    
                    if (bugunkuServisSayisi > 0)
                    {
                        // Bilgi mesajý göster (arka plan rengi ile)
                        var panel = this.Controls.Find("pnlUyari", true).FirstOrDefault() as Panel;
                        if (panel == null)
                        {
                            panel = new Panel
                            {
                                Name = "pnlUyari",
                                Location = new Point(20, 685),
                                Size = new Size(590, 40),
                                BackColor = Color.FromArgb(255, 243, 205),
                                BorderStyle = BorderStyle.FixedSingle
                            };
                            
                            var lblUyari = new Label
                            {
                                Text = $"? Bu cihaz için bugün {bugunkuServisSayisi} adet servis kaydý bulunmaktadýr!",
                                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                                ForeColor = Color.FromArgb(133, 100, 4),
                                AutoSize = false,
                                TextAlign = ContentAlignment.MiddleCenter,
                                Dock = DockStyle.Fill
                            };
                            
                            panel.Controls.Add(lblUyari);
                            this.Controls.Add(panel);
                            panel.BringToFront();
                        }
                        else
                        {
                            var lbl = panel.Controls[0] as Label;
                            if (lbl != null)
                            {
                                lbl.Text = $"? Bu cihaz için bugün {bugunkuServisSayisi} adet servis kaydý bulunmaktadýr!";
                            }
                            panel.Visible = true;
                        }
                    }
                    else
                    {
                        // Uyarý panelini gizle
                        var panel = this.Controls.Find("pnlUyari", true).FirstOrDefault() as Panel;
                        if (panel != null)
                        {
                            panel.Visible = false;
                        }
                    }
                }
            }
            catch
            {
                // Hata sessizce yakalanýr
            }
        }

        private void BtnKaydet_Click(object sender, EventArgs e)
        {
            try
            {
                // Validasyon kontrolleri
                if (cmbMusteri.SelectedValue == null)
                {
                    MessageBox.Show("Lütfen bir müþteri seçin!", "Uyarý",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cmbMusteri.Focus();
                    return;
                }

                if (cmbCihaz.SelectedValue == null)
                {
                    MessageBox.Show("Lütfen bir cihaz seçin!", "Uyarý",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cmbCihaz.Focus();
                    return;
                }

                if (cmbTeknisyen.SelectedValue == null)
                {
                    MessageBox.Show("Lütfen bir teknisyen seçin!", "Uyarý",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cmbTeknisyen.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtArizaTanimi.Text))
                {
                    MessageBox.Show("Lütfen arýza tanýmýný girin!", "Uyarý",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtArizaTanimi.Focus();
                    return;
                }

                if (cmbDurum.SelectedItem == null)
                {
                    MessageBox.Show("Lütfen durum seçin!", "Uyarý",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cmbDurum.Focus();
                    return;
                }

                // Ayný gün içinde ayný cihaz için servis kaydý var mý kontrol et
                var musteriId = (int)cmbMusteri.SelectedValue;
                var cihazId = (int)cmbCihaz.SelectedValue;
                var bugun = DateTime.Today;
                
                var ayniGunServisler = db.ServisKayitlari
                    .Include(s => s.Personel)
                    .Where(s => s.MusteriID == musteriId && 
                                s.CihazID == cihazId && 
                                s.GirisTarihi.Date == bugun &&
                                s.Durum != "Ýptal")
                    .ToList();

                if (ayniGunServisler.Any())
                {
                    var servisListesi = string.Join("\n", ayniGunServisler.Select(s => 
                        $"  • Servis #{s.ServisID} - {s.GirisTarihi:HH:mm} - {s.Durum} - Teknisyen: {s.Personel.Ad} {s.Personel.Soyad}"));
                    
                    var mesaj = $"DÝKKAT! Bu cihaz için bugün zaten {ayniGunServisler.Count} adet servis kaydý bulunmaktadýr:\n\n{servisListesi}\n\nYine de yeni bir servis kaydý oluþturmak istiyor musunuz?";
                    
                    var sonuc = MessageBox.Show(mesaj, "Ayný Gün Servis Uyarýsý",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                    
                    if (sonuc == DialogResult.No)
                    {
                        return;
                    }
                }

                var servisKayit = new ServisKayit
                {
                    MusteriID = (int)cmbMusteri.SelectedValue,
                    CihazID = (int)cmbCihaz.SelectedValue,
                    PersonelID = (int)cmbTeknisyen.SelectedValue,
                    ArizaTanimi = txtArizaTanimi.Text.Trim(),
                    YapilanIslem = txtYapilanIslem.Text.Trim(),
                    Durum = cmbDurum.Text,
                    ToplamTutar = nudTutar.Value,
                    GirisTarihi = DateTime.Now,
                    Notlar = string.Empty
                };

                db.ServisKayitlari.Add(servisKayit);
                db.SaveChanges();

                // Diðer formlara bildirim gönder
                DataChangedEventManager.OnServisDataChanged();

                MessageBox.Show($"Servis kaydý baþarýyla oluþturuldu.\nServis No: {servisKayit.ServisID}", 
                    "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Kayýt oluþturulurken bir hata oluþtu: {ex.Message}\n\nDetay: {ex.InnerException?.Message}",
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
