using System;
using System.Windows.Forms;
using System.Linq;
using WinFormsApp1.Models;
using Microsoft.EntityFrameworkCore;
using System.Drawing;

namespace WinFormsApp1
{
    public class RandevuForm : Form
    {
        private TeknikServisContext db = new TeknikServisContext();
        private DataGridView dgvRandevular;
        private ComboBox cmbMusteri, cmbDurum;
        private DateTimePicker dtpTarih;
        private TextBox txtArizaBilgisi;

        public RandevuForm()
        {
            InitializeRandevuForm();
        }

        private void InitializeRandevuForm()
        {
            this.Text = "Randevu Yönetimi";
            this.Size = new Size(1100, 650);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.None;
            this.BackColor = Color.White;
            this.Padding = new Padding(20);

            var lblBaslik = new Label
            {
                Text = "Randevu Yönetimi",
                Font = new Font("Segoe UI", 16, FontStyle.Regular),
                AutoSize = true,
                Location = new Point(20, 20)
            };

            // Randevu bilgi giriþi için kontroller
            var grpRandevu = new GroupBox
            {
                Text = "Randevu Bilgileri",
                Location = new Point(20, 70),
                Size = new Size(350, 520),
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };

            var lblMusteri = CreateLabel("Müþteri:", 30);
            cmbMusteri = new ComboBox
            {
                Location = new Point(130, 30),
                Size = new Size(200, 25),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 10)
            };

            var lblTarih = CreateLabel("Tarih:", 70);
            dtpTarih = new DateTimePicker
            {
                Location = new Point(130, 70),
                Size = new Size(200, 25),
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "dd.MM.yyyy HH:mm",
                Font = new Font("Segoe UI", 10)
            };

            var lblArizaBilgisi = CreateLabel("Arýza Bilgisi:", 110);
            txtArizaBilgisi = new TextBox
            {
                Location = new Point(130, 110),
                Size = new Size(200, 100),
                Multiline = true,
                Font = new Font("Segoe UI", 10)
            };

            var lblDurum = CreateLabel("Durum:", 220);
            cmbDurum = new ComboBox
            {
                Location = new Point(130, 220),
                Size = new Size(200, 25),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 10)
            };
            cmbDurum.Items.AddRange(new object[] { "Beklemede", "Onaylandý", "Ýptal", "Tamamlandý" });

            // Butonlar
            var btnEkle = new Button
            {
                Text = "Ekle",
                Location = new Point(20, 270),
                Size = new Size(90, 35),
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
                Location = new Point(120, 270),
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
                Location = new Point(230, 270),
                Size = new Size(100, 35),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(220, 53, 69),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10),
                Cursor = Cursors.Hand
            };
            btnSil.FlatAppearance.BorderSize = 0;
            btnSil.Click += BtnSil_Click;

            // DataGridView
            dgvRandevular = new DataGridView
            {
                Location = new Point(390, 70),
                Size = new Size(670, 520),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                RowHeadersVisible = false,
                AllowUserToAddRows = false,
                Font = new Font("Segoe UI", 10)
            };
            dgvRandevular.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvRandevular.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(52, 73, 94);
            dgvRandevular.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvRandevular.ColumnHeadersHeight = 40;
            dgvRandevular.SelectionChanged += DgvRandevular_SelectionChanged;

            // Kontrolleri gruba ekle
            grpRandevu.Controls.AddRange(new Control[]
            {
                lblMusteri, cmbMusteri,
                lblTarih, dtpTarih,
                lblArizaBilgisi, txtArizaBilgisi,
                lblDurum, cmbDurum,
                btnEkle, btnGuncelle, btnSil
            });

            // Kontrolleri forma ekle
            this.Controls.AddRange(new Control[] { lblBaslik, grpRandevu, dgvRandevular });

            // Müþteri ComboBox'ýný doldur
            LoadMusteriler();
            // Randevularý yükle
            LoadRandevular();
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

        private void LoadMusteriler()
        {
            var musteriler = db.Musteriler
                .Select(m => new { m.MusteriID, AdSoyad = m.Ad + " " + m.Soyad })
                .ToList();
            cmbMusteri.DataSource = musteriler;
            cmbMusteri.DisplayMember = "AdSoyad";
            cmbMusteri.ValueMember = "MusteriID";
        }

        private void LoadRandevular()
        {
            var randevular = db.Randevular
                .Include(r => r.Musteri)
                .Select(r => new
                {
                    r.RandevuID,
                    MusteriAdi = r.Musteri.Ad + " " + r.Musteri.Soyad,
                    r.RandevuTarihi,
                    r.ArizaBilgisi,
                    r.Durum,
                    r.OlusturmaTarihi
                })
                .OrderByDescending(r => r.RandevuTarihi)
                .ToList();

            dgvRandevular.DataSource = randevular;
        }

        private void BtnEkle_Click(object sender, EventArgs e)
        {
            if (cmbMusteri.SelectedValue == null || string.IsNullOrWhiteSpace(txtArizaBilgisi.Text))
            {
                MessageBox.Show("Lütfen gerekli alanlarý doldurun!", "Uyarý", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Ayný tarih ve saatte baþka randevu var mý kontrol et
            var secilenTarih = dtpTarih.Value;
            var mevcutRandevu = db.Randevular
                .Include(r => r.Musteri)
                .FirstOrDefault(r => r.RandevuTarihi.Year == secilenTarih.Year &&
                                     r.RandevuTarihi.Month == secilenTarih.Month &&
                                     r.RandevuTarihi.Day == secilenTarih.Day &&
                                     r.RandevuTarihi.Hour == secilenTarih.Hour &&
                                     r.RandevuTarihi.Minute == secilenTarih.Minute);

            if (mevcutRandevu != null)
            {
                var musteriAdi = $"{mevcutRandevu.Musteri.Ad} {mevcutRandevu.Musteri.Soyad}";
                MessageBox.Show($"Bu tarih ve saatte zaten bir randevu bulunmaktadýr!\n\nMüþteri: {musteriAdi}\nTarih: {mevcutRandevu.RandevuTarihi:dd.MM.yyyy HH:mm}", 
                    "Randevu Çakýþmasý", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var randevu = new Randevu
            {
                MusteriID = (int)cmbMusteri.SelectedValue,
                RandevuTarihi = dtpTarih.Value,
                ArizaBilgisi = txtArizaBilgisi.Text,
                Durum = cmbDurum.Text,
                OlusturmaTarihi = DateTime.Now
            };

            db.Randevular.Add(randevu);
            db.SaveChanges();
            LoadRandevular();
            MessageBox.Show("Randevu baþarýyla eklendi.");
        }

        private void BtnGuncelle_Click(object sender, EventArgs e)
        {
            if (dgvRandevular.SelectedRows.Count == 0) return;

            var randevuId = (int)dgvRandevular.SelectedRows[0].Cells["RandevuID"].Value;
            var randevu = db.Randevular.Find(randevuId);

            if (randevu != null)
            {
                // Ayný tarih ve saatte baþka randevu var mý kontrol et (kendi randevusu hariç)
                var secilenTarih = dtpTarih.Value;
                var mevcutRandevu = db.Randevular
                    .Include(r => r.Musteri)
                    .FirstOrDefault(r => r.RandevuID != randevuId &&
                                         r.RandevuTarihi.Year == secilenTarih.Year &&
                                         r.RandevuTarihi.Month == secilenTarih.Month &&
                                         r.RandevuTarihi.Day == secilenTarih.Day &&
                                         r.RandevuTarihi.Hour == secilenTarih.Hour &&
                                         r.RandevuTarihi.Minute == secilenTarih.Minute);

                if (mevcutRandevu != null)
                {
                    var musteriAdi = $"{mevcutRandevu.Musteri.Ad} {mevcutRandevu.Musteri.Soyad}";
                    MessageBox.Show($"Bu tarih ve saatte zaten bir randevu bulunmaktadýr!\n\nMüþteri: {musteriAdi}\nTarih: {mevcutRandevu.RandevuTarihi:dd.MM.yyyy HH:mm}", 
                        "Randevu Çakýþmasý", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                randevu.MusteriID = (int)cmbMusteri.SelectedValue;
                randevu.RandevuTarihi = dtpTarih.Value;
                randevu.ArizaBilgisi = txtArizaBilgisi.Text;
                randevu.Durum = cmbDurum.Text;

                db.SaveChanges();
                LoadRandevular();
                MessageBox.Show("Randevu baþarýyla güncellendi.");
            }
        }

        private void BtnSil_Click(object sender, EventArgs e)
        {
            if (dgvRandevular.SelectedRows.Count == 0) return;

            if (MessageBox.Show("Seçili randevuyu silmek istediðinize emin misiniz?", "Onay",
                MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                var randevuId = (int)dgvRandevular.SelectedRows[0].Cells["RandevuID"].Value;
                var randevu = db.Randevular.Find(randevuId);

                if (randevu != null)
                {
                    db.Randevular.Remove(randevu);
                    db.SaveChanges();
                    LoadRandevular();
                    MessageBox.Show("Randevu baþarýyla silindi.");
                }
            }
        }

        private void DgvRandevular_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvRandevular.SelectedRows.Count > 0)
            {
                var randevuId = (int)dgvRandevular.SelectedRows[0].Cells["RandevuID"].Value;
                var randevu = db.Randevular.Find(randevuId);

                if (randevu != null)
                {
                    cmbMusteri.SelectedValue = randevu.MusteriID;
                    dtpTarih.Value = randevu.RandevuTarihi;
                    txtArizaBilgisi.Text = randevu.ArizaBilgisi;
                    cmbDurum.Text = randevu.Durum;
                }
            }
        }
    }
}
