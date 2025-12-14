using System;
using System.Windows.Forms;
using System.Linq;
using WinFormsApp1.Models;
using Microsoft.EntityFrameworkCore;
using System.Drawing;
using WinFormsApp1.Helpers;

namespace WinFormsApp1
{
    public class CihazForm : Form
    {
        private TeknikServisContext db = new TeknikServisContext();
        private DataGridView dgvCihazlar;
        private ComboBox cmbMusteri;
        private ComboBox cmbCihazTipi;
        private TextBox txtMarka, txtModel, txtSeriNo, txtIMEI;
        private Label lblSeriNo, lblIMEI;
        private CheckBox chkKronikSorun;
        private TextBox txtKronikSorunAciklama;

        public CihazForm()
        {
            InitializeCihazForm();
            
            // Event'lere abone ol
            DataChangedEventManager.CihazDataChanged += OnCihazDataChanged;
            DataChangedEventManager.MusteriDataChanged += OnMusteriDataChanged;
            
            this.FormClosed += (s, e) =>
            {
                DataChangedEventManager.CihazDataChanged -= OnCihazDataChanged;
                DataChangedEventManager.MusteriDataChanged -= OnMusteriDataChanged;
            };
        }

        private void OnCihazDataChanged(object sender, EventArgs e)
        {
            LoadCihazlar();
        }

        private void OnMusteriDataChanged(object sender, EventArgs e)
        {
            LoadMusteriler();
            LoadCihazlar();
        }

        private void InitializeCihazForm()
        {
            this.Text = "Cihaz Yönetimi";
            this.Size = new Size(1000, 650);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.None;
            this.BackColor = Color.White;
            this.Padding = new Padding(20);

            var lblBaslik = new Label
            {
                Text = "Cihaz Yönetimi",
                Font = new Font("Segoe UI", 16, FontStyle.Regular),
                AutoSize = true,
                Location = new Point(20, 20)
            };

            // Cihaz bilgi girişi için kontroller
            var grpCihaz = new GroupBox
            {
                Text = "Cihaz Bilgileri",
                Location = new Point(20, 70),
                Size = new Size(320, 520),
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };

            var lblMusteri = CreateLabel("Müşteri:", 30);
            cmbMusteri = new ComboBox
            {
                Location = new Point(120, 30),
                Size = new Size(170, 25),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 10)
            };

            var lblCihazTipi = CreateLabel("Cihaz Tipi:", 70);
            cmbCihazTipi = new ComboBox
            {
                Location = new Point(120, 70),
                Size = new Size(170, 25),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 10)
            };
            cmbCihazTipi.Items.AddRange(new object[] { "Telefon", "Laptop", "Tablet", "Akıllı Saat", "Bilgisayar", "Diğer" });
            cmbCihazTipi.SelectedIndex = 0;
            cmbCihazTipi.SelectedIndexChanged += CmbCihazTipi_SelectedIndexChanged;

            var lblMarka = CreateLabel("Marka:", 110);
            txtMarka = new TextBox
            {
                Location = new Point(120, 110),
                Size = new Size(170, 25),
                Font = new Font("Segoe UI", 10)
            };

            var lblModel = CreateLabel("Model:", 150);
            txtModel = new TextBox
            {
                Location = new Point(120, 150),
                Size = new Size(170, 25),
                Font = new Font("Segoe UI", 10)
            };

            // Dinamik Seri No / IMEI alanı
            lblSeriNo = CreateLabel("Seri No:", 190);
            txtSeriNo = new TextBox
            {
                Location = new Point(120, 190),
                Size = new Size(170, 25),
                Font = new Font("Segoe UI", 10),
                PlaceholderText = "Seri numarasını girin..."
            };

            lblIMEI = CreateLabel("IMEI:", 230);
            lblIMEI.Visible = false;
            txtIMEI = new TextBox
            {
                Location = new Point(120, 230),
                Size = new Size(170, 25),
                Font = new Font("Segoe UI", 10),
                Visible = false,
                PlaceholderText = "IMEI numarasını girin...",
                MaxLength = 15
            };

            // Kronik Sorun kontrolleri
            chkKronikSorun = new CheckBox
            {
                Text = "⚠️ Kronik Sorun",
                Location = new Point(20, 270),
                Size = new Size(150, 25),
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(220, 53, 69)
            };
            chkKronikSorun.CheckedChanged += ChkKronikSorun_CheckedChanged;

            var lblKronikAciklama = new Label
            {
                Text = "Kronik Sorun Açıklaması:",
                Location = new Point(20, 300),
                AutoSize = true,
                Font = new Font("Segoe UI", 9)
            };

            txtKronikSorunAciklama = new TextBox
            {
                Location = new Point(20, 320),
                Size = new Size(270, 40),
                Font = new Font("Segoe UI", 9),
                Multiline = true,
                Enabled = false,
                ScrollBars = ScrollBars.Vertical,
                PlaceholderText = "Kronik sorun açıklamasını girin..."
            };

            // Butonlar
            var btnEkle = new Button
            {
                Text = "Ekle",
                Location = new Point(20, 370),
                Size = new Size(85, 35),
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
                Location = new Point(115, 370),
                Size = new Size(85, 35),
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
                Location = new Point(210, 370),
                Size = new Size(80, 35),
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
                Location = new Point(20, 415),
                Size = new Size(270, 35),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(108, 117, 125),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10),
                Cursor = Cursors.Hand
            };
            btnTemizle.FlatAppearance.BorderSize = 0;
            btnTemizle.Click += (s, ev) => TemizleFormu();

            var btnKronikSorunlar = new Button
            {
                Text = "⚠️ Kronik Sorunlar Listesi",
                Location = new Point(20, 460),
                Size = new Size(270, 35),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(220, 53, 69),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnKronikSorunlar.FlatAppearance.BorderSize = 0;
            btnKronikSorunlar.Click += BtnKronikSorunlar_Click;

 
            dgvCihazlar = new DataGridView
            {
                Location = new Point(360, 70),
                Size = new Size(600, 520),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                RowHeadersVisible = false,
                AllowUserToAddRows = false,
                Font = new Font("Segoe UI", 10)
            };
            dgvCihazlar.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvCihazlar.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(52, 73, 94);
            dgvCihazlar.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvCihazlar.ColumnHeadersHeight = 40;
            dgvCihazlar.SelectionChanged += DgvCihazlar_SelectionChanged;

            // Kontrolleri gruba ekle
            grpCihaz.Controls.AddRange(new Control[]
            {
                lblMusteri, cmbMusteri,
                lblCihazTipi, cmbCihazTipi,
                lblMarka, txtMarka,
                lblModel, txtModel,
                lblSeriNo, txtSeriNo,
                lblIMEI, txtIMEI,
                chkKronikSorun, lblKronikAciklama, txtKronikSorunAciklama,
                btnEkle, btnGuncelle, btnSil, btnTemizle, btnKronikSorunlar
            });

            // Kontrolleri forma ekle
            this.Controls.AddRange(new Control[] { lblBaslik, grpCihaz, dgvCihazlar });

            // Müşteri ComboBox'ını doldur
            LoadMusteriler();
            // Cihazları yükle
            LoadCihazlar();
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
            cmbCihazTipi.SelectedIndex = 0;
            txtMarka.Clear();
            txtModel.Clear();
            txtSeriNo.Clear();
            txtIMEI.Clear();
            chkKronikSorun.Checked = false;
            txtKronikSorunAciklama.Clear();
            if (cmbMusteri.Items.Count > 0)
                cmbMusteri.SelectedIndex = 0;
            dgvCihazlar.ClearSelection();
            UpdateSeriNoIMEIVisibility();
        }

        private void LoadMusteriler()
        {
            try
            {
                var musteriler = db.Musteriler
                    .OrderBy(m => m.Ad)
                    .ThenBy(m => m.Soyad)
                    .ToList();
                
                if (musteriler.Count == 0)
                {
                    MessageBox.Show("Henüz kayıtlı müşteri bulunmamaktadır.\nÖnce müşteri ekleyiniz.", 
                        "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                
                cmbMusteri.DataSource = musteriler;
                cmbMusteri.DisplayMember = "Ad";
                cmbMusteri.ValueMember = "MusteriID";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Müşteri listesi yüklenirken hata oluştu: {ex.Message}", 
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadCihazlar()
        {
            try
            {
                var cihazlar = db.Cihazlar
                    .Include(c => c.Musteri)
                    .Include(c => c.ServisKayitlari)
                    .Select(c => new
                    {
                        c.CihazID,
                        MusteriAdi = c.Musteri.Ad + " " + c.Musteri.Soyad,
                        c.CihazTipi,
                        c.Marka,
                        c.Model,
                        c.SeriNo,
                        c.IMEI,
                        ServisSayisi = c.ServisKayitlari.Count,
                        // Manuel işaretleme veya 2+ servis = kronik sorun
                        KronikSorun = c.KronikSorun || c.ServisKayitlari.Count >= 2 ? "⚠️ Evet" : "Hayır",
                        c.KayitTarihi
                    })
                    .OrderByDescending(c => c.KayitTarihi)
                    .ToList();

                dgvCihazlar.DataSource = cihazlar;
                
                // Sütun başlıklarını düzenle
                if (dgvCihazlar.Columns["SeriNo"] != null)
                    dgvCihazlar.Columns["SeriNo"].HeaderText = "Seri No";
                if (dgvCihazlar.Columns["IMEI"] != null)
                    dgvCihazlar.Columns["IMEI"].HeaderText = "IMEI";
                if (dgvCihazlar.Columns["KronikSorun"] != null)
                {
                    dgvCihazlar.Columns["KronikSorun"].HeaderText = "Kronik Sorun";
                    dgvCihazlar.Columns["KronikSorun"].DefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                }
                if (dgvCihazlar.Columns["ServisSayisi"] != null)
                {
                    dgvCihazlar.Columns["ServisSayisi"].HeaderText = "Servis Sayısı";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Cihaz listesi yüklenirken hata oluştu: {ex.Message}", 
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnEkle_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbMusteri.SelectedValue == null)
                {
                    MessageBox.Show("Lütfen bir müşteri seçin!", "Uyarı", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (cmbCihazTipi.SelectedItem == null ||
                    string.IsNullOrWhiteSpace(txtMarka.Text) ||
                    string.IsNullOrWhiteSpace(txtModel.Text))
                {
                    MessageBox.Show("Lütfen gerekli alanları doldurun (Cihaz Tipi, Marka, Model)!", 
                        "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var cihazTipi = cmbCihazTipi.SelectedItem.ToString();
                
                // Telefon için IMEI zorunlu
                if (cihazTipi == "Telefon" && string.IsNullOrWhiteSpace(txtIMEI.Text))
                {
                    MessageBox.Show("Telefon için IMEI numarası zorunludur!", 
                        "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var cihaz = new Cihaz
                {
                    MusteriID = (int)cmbMusteri.SelectedValue,
                    CihazTipi = cihazTipi,
                    Marka = txtMarka.Text.Trim(),
                    Model = txtModel.Text.Trim(),
                    SeriNo = !string.IsNullOrWhiteSpace(txtSeriNo.Text) ? txtSeriNo.Text.Trim() : null,
                    IMEI = cihazTipi == "Telefon" && !string.IsNullOrWhiteSpace(txtIMEI.Text) ? txtIMEI.Text.Trim() : null,
                    KayitTarihi = DateTime.Now,
                    KronikSorun = chkKronikSorun.Checked,
                    KronikSorunAciklama = chkKronikSorun.Checked ? txtKronikSorunAciklama.Text.Trim() : null
                };

                db.Cihazlar.Add(cihaz);
                db.SaveChanges();
                
                // Diğer formlara bildirim gönder
                DataChangedEventManager.OnCihazDataChanged();
                
                LoadCihazlar();
                TemizleFormu();
                MessageBox.Show("Cihaz başarıyla eklendi.", "Bilgi", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Cihaz eklenirken hata oluştu: {ex.Message}", 
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnGuncelle_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvCihazlar.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Lütfen güncellenecek cihazı seçin!", "Uyarı",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (cmbCihazTipi.SelectedItem == null ||
                    string.IsNullOrWhiteSpace(txtMarka.Text) ||
                    string.IsNullOrWhiteSpace(txtModel.Text))
                {
                    MessageBox.Show("Lütfen gerekli alanları doldurun (Cihaz Tipi, Marka, Model)!", 
                        "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var cihazTipi = cmbCihazTipi.SelectedItem.ToString();
                
                // Telefon için IMEI zorunlu
                if (cihazTipi == "Telefon" && string.IsNullOrWhiteSpace(txtIMEI.Text))
                {
                    MessageBox.Show("Telefon için IMEI numarası zorunludur!", 
                        "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var cihazId = (int)dgvCihazlar.SelectedRows[0].Cells["CihazID"].Value;
                var cihaz = db.Cihazlar.Find(cihazId);

                if (cihaz != null)
                {
                    cihaz.MusteriID = (int)cmbMusteri.SelectedValue;
                    cihaz.CihazTipi = cihazTipi;
                    cihaz.Marka = txtMarka.Text.Trim();
                    cihaz.Model = txtModel.Text.Trim();
                    cihaz.SeriNo = !string.IsNullOrWhiteSpace(txtSeriNo.Text) ? txtSeriNo.Text.Trim() : null;
                    cihaz.IMEI = cihazTipi == "Telefon" && !string.IsNullOrWhiteSpace(txtIMEI.Text) ? txtIMEI.Text.Trim() : null;
                    cihaz.KronikSorun = chkKronikSorun.Checked;
                    cihaz.KronikSorunAciklama = chkKronikSorun.Checked ? txtKronikSorunAciklama.Text.Trim() : null;

                    db.SaveChanges();
                    
                    // Diğer formlara bildirim gönder
                    DataChangedEventManager.OnCihazDataChanged();
                    
                    LoadCihazlar();
                    TemizleFormu();
                    MessageBox.Show("Cihaz başarıyla güncellendi.", "Bilgi",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Cihaz güncellenirken hata oluştu: {ex.Message}", 
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnSil_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvCihazlar.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Lütfen silinecek cihazı seçin!", "Uyarı",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var cihazId = (int)dgvCihazlar.SelectedRows[0].Cells["CihazID"].Value;
                var cihaz = db.Cihazlar
                    .Include(c => c.ServisKayitlari)
                    .FirstOrDefault(c => c.CihazID == cihazId);

                if (cihaz == null)
                {
                    MessageBox.Show("Cihaz bulunamadı!", "Hata",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                var servisSayisi = cihaz.ServisKayitlari?.Count ?? 0;
                var onayMesaji = servisSayisi > 0
                    ? $"Bu cihaza ait {servisSayisi} adet servis kaydı bulunmaktadır.\nCihazı ve tüm ilişkili servis kayıtlarını silmek istediğinize emin misiniz?"
                    : "Seçili cihazı silmek istediğinize emin misiniz?";

                if (MessageBox.Show(onayMesaji, "Onay",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    // İlişkili servis kayıtlarını önce sil
                    if (cihaz.ServisKayitlari != null && cihaz.ServisKayitlari.Count > 0)
                    {
                        db.ServisKayitlari.RemoveRange(cihaz.ServisKayitlari);
                    }

                    db.Cihazlar.Remove(cihaz);
                    db.SaveChanges();
                    
                    // Diğer formlara bildirim gönder
                    DataChangedEventManager.OnCihazDataChanged();
                    
                    LoadCihazlar();
                    TemizleFormu();
                    MessageBox.Show("Cihaz başarıyla silindi.", "Bilgi",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Cihaz silinirken hata oluştu: {ex.Message}", 
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvCihazlar_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvCihazlar.SelectedRows.Count > 0)
            {
                var cihazId = (int)dgvCihazlar.SelectedRows[0].Cells["CihazID"].Value;
                var cihaz = db.Cihazlar.Find(cihazId);

                if (cihaz != null)
                {
                    cmbMusteri.SelectedValue = cihaz.MusteriID;
                    
                    // Cihaz tipini ComboBox'ta seç
                    var index = cmbCihazTipi.Items.IndexOf(cihaz.CihazTipi);
                    if (index >= 0)
                        cmbCihazTipi.SelectedIndex = index;
                    else
                        cmbCihazTipi.SelectedIndex = cmbCihazTipi.Items.Count - 1; // "Diğer"
                    
                    txtMarka.Text = cihaz.Marka;
                    txtModel.Text = cihaz.Model;
                    txtSeriNo.Text = cihaz.SeriNo ?? "";
                    txtIMEI.Text = cihaz.IMEI ?? "";
                    chkKronikSorun.Checked = cihaz.KronikSorun;
                    txtKronikSorunAciklama.Text = cihaz.KronikSorunAciklama ?? "";
                    
                    UpdateSeriNoIMEIVisibility();
                }
            }
        }

        private void CmbCihazTipi_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateSeriNoIMEIVisibility();
        }

        private void UpdateSeriNoIMEIVisibility()
        {
            var cihazTipi = cmbCihazTipi.SelectedItem?.ToString() ?? "";
            
            if (cihazTipi == "Telefon")
            {
                // Telefon için hem Seri No hem IMEI göster
                lblSeriNo.Visible = true;
                txtSeriNo.Visible = true;
                lblIMEI.Visible = true;
                txtIMEI.Visible = true;
            }
            else
            {
                // Diğer cihazlar için sadece Seri No göster
                lblSeriNo.Visible = true;
                txtSeriNo.Visible = true;
                lblIMEI.Visible = false;
                txtIMEI.Visible = false;
            }
        }

        private void ChkKronikSorun_CheckedChanged(object sender, EventArgs e)
        {
            txtKronikSorunAciklama.Enabled = chkKronikSorun.Checked;
            if (!chkKronikSorun.Checked)
            {
                txtKronikSorunAciklama.Clear();
            }
        }

        private void BtnKronikSorunlar_Click(object sender, EventArgs e)
        {
            var kronikSorunForm = new KronikSorunlarForm();
            kronikSorunForm.ShowDialog();
        }
    }
}