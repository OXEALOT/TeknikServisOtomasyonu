using System;
using System.Windows.Forms;
using System.Linq;
using WinFormsApp1.Models;
using Microsoft.EntityFrameworkCore;
using System.Drawing;

namespace WinFormsApp1
{
    public class ServisForm : Form
    {
        private TeknikServisContext db = new TeknikServisContext();
        private DataGridView dgvServisler;
        private TextBox txtArama;
        private ComboBox cmbDurumFiltre;
        private Label lblOzet;

        public ServisForm()
        {
            InitializeServisForm();
        }

        private void InitializeServisForm()
        {
            this.Text = "Servis Kayıtları";
            this.Size = new Size(1200, 700);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.None;
            this.BackColor = Color.White;
            this.Padding = new Padding(20);

            CreateBaslik();
            CreateFiltrePaneli();
            CreateDataGridView();
            CreateOzetPaneli();

            LoadServisler();
        }

        private void CreateBaslik()
        {
            var lblBaslik = new Label
            {
                Text = "Servis Kayıtları",
                Font = new Font("Segoe UI", 16, FontStyle.Regular),
                AutoSize = true,
                Location = new Point(20, 20)
            };
            this.Controls.Add(lblBaslik);
        }

        private void CreateFiltrePaneli()
        {
            var pnlFiltre = new Panel
            {
                Location = new Point(20, 60),
                Size = new Size(1140, 50),
                BackColor = Color.FromArgb(248, 249, 250),
                BorderStyle = BorderStyle.FixedSingle
            };

            // Arama
            var lblArama = new Label
            {
                Text = " Ara:",
                Location = new Point(10, 15),
                AutoSize = true,
                Font = new Font("Segoe UI", 10)
            };

            txtArama = new TextBox
            {
                Location = new Point(70, 12),
                Size = new Size(300, 25),
                Font = new Font("Segoe UI", 10),
                PlaceholderText = "Müşteri, cihaz, IMEI, seri no..."
            };
            txtArama.TextChanged += (s, e) => LoadServisler();

            // Durum filtresi
            var lblDurum = new Label
            {
                Text = "Durum:",
                Location = new Point(390, 15),
                AutoSize = true,
                Font = new Font("Segoe UI", 10)
            };

            cmbDurumFiltre = new ComboBox
            {
                Location = new Point(450, 12),
                Size = new Size(150, 25),

                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 10)
            };
            cmbDurumFiltre.Items.AddRange(new object[] { "Tümü", "Beklemede", "İşlemde", "Tamamlandı", "İptal" });
            cmbDurumFiltre.SelectedIndex = 0;
            cmbDurumFiltre.SelectedIndexChanged += (s, e) => LoadServisler();

            // Butonlar
            var btnYenile = CreateButton("🔎", new Point(960, 9), new Size(35, 32), Color.FromArgb(52, 73, 94));
            btnYenile.Click += (s, e) => LoadServisler();

            var btnYeniKayit = CreateButton("Yeni Kayıt", new Point(1000, 9), new Size(120, 32), Color.FromArgb(40, 167, 69));
            btnYeniKayit.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnYeniKayit.Click += BtnYeniKayit_Click;

            pnlFiltre.Controls.AddRange(new Control[] { 
                lblArama, txtArama, lblDurum, cmbDurumFiltre, btnYenile, btnYeniKayit 
            });
            this.Controls.Add(pnlFiltre);
        }

        private void CreateDataGridView()
        {
            dgvServisler = new DataGridView
            {
                Location = new Point(20, 120),
                Size = new Size(1140, 520),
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
            dgvServisler.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvServisler.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(52, 73, 94);
            dgvServisler.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvServisler.ColumnHeadersHeight = 40;
            dgvServisler.CellDoubleClick += DgvServisler_CellDoubleClick;
            this.Controls.Add(dgvServisler);
        }

        private void CreateOzetPaneli()
        {
            var pnlOzet = new Panel
            {
                Location = new Point(20, 650),
                Size = new Size(1140, 40),
                BackColor = Color.FromArgb(248, 249, 250),
                BorderStyle = BorderStyle.FixedSingle
            };

            lblOzet = new Label
            {
                Text = "Toplam Kayıt: 0",
                Location = new Point(10, 10),
                AutoSize = true,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };

            pnlOzet.Controls.Add(lblOzet);
            this.Controls.Add(pnlOzet);
        }

        private Button CreateButton(string text, Point location, Size size, Color backColor)
        {
            var btn = new Button
            {
                Text = text,
                Location = location,
                Size = size,
                FlatStyle = FlatStyle.Flat,
                BackColor = backColor,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }


        private void LoadServisler()
        {
            try
            {
                var query = db.ServisKayitlari
                    .Include(s => s.Musteri)
                    .Include(s => s.Cihaz)
                    .Include(s => s.Personel)
                    .AsQueryable();

                // Arama
                if (!string.IsNullOrWhiteSpace(txtArama.Text))
                {
                    var ara = txtArama.Text.ToLower();
                    query = query.Where(s =>
                        s.Musteri.Ad.ToLower().Contains(ara) ||
                        s.Musteri.Soyad.ToLower().Contains(ara) ||
                        s.Cihaz.Marka.ToLower().Contains(ara) ||
                        s.Cihaz.Model.ToLower().Contains(ara) ||
                        (s.Cihaz.IMEI != null && s.Cihaz.IMEI.ToLower().Contains(ara)) ||
                        (s.Cihaz.SeriNo != null && s.Cihaz.SeriNo.ToLower().Contains(ara)) ||
                        s.Personel.Ad.ToLower().Contains(ara) ||
                        s.Personel.Soyad.ToLower().Contains(ara) ||
                        s.ArizaTanimi.ToLower().Contains(ara));
                }

                // Durum filtresi
                if (cmbDurumFiltre.Text != "Tümü")
                {
                    query = query.Where(s => s.Durum == cmbDurumFiltre.Text);
                }

                var servisler = query
                    .OrderByDescending(s => s.GirisTarihi)
                    .Select(s => new
                    {
                        s.ServisID,
                        MusteriAdi = s.Musteri.Ad + " " + s.Musteri.Soyad,
                        Telefon = s.Musteri.Telefon,
                        Cihaz = s.Cihaz.CihazTipi + " - " + s.Cihaz.Marka + " " + s.Cihaz.Model,
                        Teknisyen = s.Personel.Ad + " " + s.Personel.Soyad,
                        s.ArizaTanimi,
                        s.Durum,
                        GirisTarihi = s.GirisTarihi.ToString("dd.MM.yyyy HH:mm"),
                        CikisTarihi = s.CikisTarihi.HasValue ? s.CikisTarihi.Value.ToString("dd.MM.yyyy HH:mm") : "-",
                        Tutar = s.ToplamTutar.ToString("N2") + " ₺"
                    })
                    .ToList();

                dgvServisler.DataSource = servisler;
                RenklendiDurum();
                
                // Özet güncelle
                var beklemede = servisler.Count(s => s.Durum == "Beklemede");
                var islemde = servisler.Count(s => s.Durum == "İşlemde");
                var tamamlandi = servisler.Count(s => s.Durum == "Tamamlandı");
                
                lblOzet.Text = $"Toplam: {servisler.Count} | " +
                              $"Beklemede: {beklemede} | " +
                              $"İşlemde: {islemde} | " +
                              $"Tamamlandı: {tamamlandi}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Hata: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RenklendiDurum()
        {
            if (dgvServisler.Columns["Durum"] == null) return;

            foreach (DataGridViewRow row in dgvServisler.Rows)
            {
                var cell = row.Cells["Durum"];
                if (cell.Value == null) continue;

                var durum = cell.Value.ToString().ToLower();
                cell.Style.Font = new Font("Segoe UI", 9, FontStyle.Bold);

                switch (durum)
                {
                    case "beklemede":
                        cell.Style.BackColor = Color.FromArgb(255, 241, 184);
                        cell.Style.ForeColor = Color.FromArgb(146, 111, 12);
                        break;
                    case "işlemde":
                        cell.Style.BackColor = Color.FromArgb(186, 210, 253);
                        cell.Style.ForeColor = Color.FromArgb(36, 97, 255);
                        break;
                    case "tamamlandı":
                        cell.Style.BackColor = Color.FromArgb(187, 247, 208);
                        cell.Style.ForeColor = Color.FromArgb(21, 128, 61);
                        break;
                    case "iptal":
                        cell.Style.BackColor = Color.FromArgb(254, 202, 202);
                        cell.Style.ForeColor = Color.FromArgb(185, 28, 28);
                        break;
                }
            }
        }


        private void BtnYeniKayit_Click(object sender, EventArgs e)
        {
            var form = new ServisKayitForm();
            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadServisler();
            }
        }

        private void DgvServisler_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            try
            {
                var servisId = (int)dgvServisler.Rows[e.RowIndex].Cells["ServisID"].Value;
                var form = new ServisDetayForm(servisId);
                if (form.ShowDialog() == DialogResult.OK)
                {
                    LoadServisler();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Hata: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
