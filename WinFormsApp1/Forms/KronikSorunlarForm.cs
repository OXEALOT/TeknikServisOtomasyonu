using System;
using System.Windows.Forms;
using System.Linq;
using WinFormsApp1.Models;
using Microsoft.EntityFrameworkCore;
using System.Drawing;

namespace WinFormsApp1
{
    public class KronikSorunlarForm : Form
    {
        private TeknikServisContext db = new TeknikServisContext();
        private DataGridView dgvKronikSorunlar;
        private Label lblToplamKronikCihaz;
        private TextBox txtArama;

        public KronikSorunlarForm()
        {
            InitializeKronikSorunlarForm();
        }

        private void InitializeKronikSorunlarForm()
        {
            this.Text = "Kronik Sorunlar Listesi";
            this.Size = new Size(1200, 700);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.White;
            this.Padding = new Padding(20);

            var lblBaslik = new Label
            {
                Text = "Kronik Sorunlu Cihazlar",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Color.FromArgb(220, 53, 69),
                AutoSize = true,
                Location = new Point(20, 20)
            };

            var lblAciklama = new Label
            {
                Text = "Bu listede sýk sýk servis gören veya kronik sorunu olan cihazlar gösterilmektedir.",
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.Gray,
                AutoSize = true,
                Location = new Point(20, 55)
            };

            // Arama paneli
            var pnlArama = new Panel
            {
                Location = new Point(20, 90),
                Size = new Size(1140, 50),
                BackColor = Color.FromArgb(248, 249, 250),
                BorderStyle = BorderStyle.FixedSingle
            };

            var lblArama = new Label
            {
                Text = "Ara:",
                Location = new Point(10, 15),
                AutoSize = true,
                Font = new Font("Segoe UI", 10)
            };

            txtArama = new TextBox
            {
                Location = new Point(50, 12),
                Size = new Size(300, 25),
                Font = new Font("Segoe UI", 10)
            };
            txtArama.TextChanged += TxtArama_TextChanged;

            lblToplamKronikCihaz = new Label
            {
                Text = "Toplam Kronik Cihaz: 0",
                Location = new Point(400, 15),
                AutoSize = true,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(220, 53, 69)
            };

            var btnYenile = new Button
            {
                Text = "Yenile",
                Location = new Point(1000, 10),
                Size = new Size(120, 30),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(52, 73, 94),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10),
                Cursor = Cursors.Hand
            };
            btnYenile.FlatAppearance.BorderSize = 0;
            btnYenile.Click += (s, e) => LoadKronikSorunlar();

            pnlArama.Controls.AddRange(new Control[] { lblArama, txtArama, lblToplamKronikCihaz, btnYenile });

            // DataGridView
            dgvKronikSorunlar = new DataGridView
            {
                Location = new Point(20, 150),
                Size = new Size(1140, 460),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                RowHeadersVisible = false,
                AllowUserToAddRows = false,
                ReadOnly = true,
                Font = new Font("Segoe UI", 10)
            };
            dgvKronikSorunlar.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvKronikSorunlar.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(220, 53, 69);
            dgvKronikSorunlar.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvKronikSorunlar.ColumnHeadersHeight = 40;
            dgvKronikSorunlar.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 249, 250);
            dgvKronikSorunlar.CellDoubleClick += DgvKronikSorunlar_CellDoubleClick;

            // Kapat butonu
            var btnKapat = new Button
            {
                Text = "Kapat",
                Location = new Point(1040, 620),
                Size = new Size(120, 35),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(108, 117, 125),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10),
                Cursor = Cursors.Hand
            };
            btnKapat.FlatAppearance.BorderSize = 0;
            btnKapat.Click += (s, e) => this.Close();

            this.Controls.AddRange(new Control[] { lblBaslik, lblAciklama, pnlArama, dgvKronikSorunlar, btnKapat });

            LoadKronikSorunlar();
        }

        private void LoadKronikSorunlar(string aramaMetni = "")
        {
            try
            {
                
                var query = db.Cihazlar
                    .Include(c => c.Musteri)
                    .Include(c => c.ServisKayitlari)
                    .Where(c => c.KronikSorun == true || c.ServisKayitlari.Count >= 2);

                if (!string.IsNullOrWhiteSpace(aramaMetni))
                {
                    query = query.Where(c =>
                        c.CihazTipi.Contains(aramaMetni) ||
                        c.Marka.Contains(aramaMetni) ||
                        c.Model.Contains(aramaMetni) ||
                        c.SeriNo.Contains(aramaMetni) ||
                        c.Musteri.Ad.Contains(aramaMetni) ||
                        c.Musteri.Soyad.Contains(aramaMetni) ||
                        (c.KronikSorunAciklama != null && c.KronikSorunAciklama.Contains(aramaMetni))
                    );
                }

                var kronikCihazlar = query
                    .Select(c => new
                    {
                        c.CihazID,
                        MusteriAdi = c.Musteri.Ad + " " + c.Musteri.Soyad,
                        MusteriTelefon = c.Musteri.Telefon,
                        c.CihazTipi,
                        c.Marka,
                        c.Model,
                        c.SeriNo,
                        ServisSayisi = c.ServisKayitlari.Count,
                        KronikTipi = c.KronikSorun ? "Manuel" : "Otomatik",
                        SonServisTarihi = c.ServisKayitlari.OrderByDescending(s => s.GirisTarihi).FirstOrDefault() != null 
                            ? c.ServisKayitlari.OrderByDescending(s => s.GirisTarihi).FirstOrDefault().GirisTarihi 
                            : (DateTime?)null,
                        KronikSorunAciklama = c.KronikSorunAciklama ?? 
                            (c.ServisKayitlari.OrderByDescending(s => s.GirisTarihi).FirstOrDefault() != null 
                            ? c.ServisKayitlari.OrderByDescending(s => s.GirisTarihi).FirstOrDefault().ArizaTanimi 
                            : "Belirtilmemiþ"),
                        c.KayitTarihi
                    })
                    .OrderByDescending(c => c.ServisSayisi)
                    .ThenByDescending(c => c.SonServisTarihi)
                    .ToList();

                dgvKronikSorunlar.DataSource = kronikCihazlar;

                // Sütun baþlýklarýný düzenle
                if (dgvKronikSorunlar.Columns["CihazID"] != null)
                    dgvKronikSorunlar.Columns["CihazID"].HeaderText = "Cihaz ID";
                if (dgvKronikSorunlar.Columns["MusteriAdi"] != null)
                    dgvKronikSorunlar.Columns["MusteriAdi"].HeaderText = "Müþteri Adý";
                if (dgvKronikSorunlar.Columns["MusteriTelefon"] != null)
                    dgvKronikSorunlar.Columns["MusteriTelefon"].HeaderText = "Telefon";
                if (dgvKronikSorunlar.Columns["CihazTipi"] != null)
                    dgvKronikSorunlar.Columns["CihazTipi"].HeaderText = "Cihaz Tipi";
                if (dgvKronikSorunlar.Columns["ServisSayisi"] != null)
                {
                    dgvKronikSorunlar.Columns["ServisSayisi"].HeaderText = "Servis Sayýsý";
                    dgvKronikSorunlar.Columns["ServisSayisi"].DefaultCellStyle.ForeColor = Color.FromArgb(220, 53, 69);
                    dgvKronikSorunlar.Columns["ServisSayisi"].DefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                }
                if (dgvKronikSorunlar.Columns["KronikTipi"] != null)
                    dgvKronikSorunlar.Columns["KronikTipi"].HeaderText = "Kronik Tipi";
                if (dgvKronikSorunlar.Columns["SonServisTarihi"] != null)
                {
                    dgvKronikSorunlar.Columns["SonServisTarihi"].HeaderText = "Son Servis Tarihi";
                    dgvKronikSorunlar.Columns["SonServisTarihi"].DefaultCellStyle.Format = "dd.MM.yyyy";
                }
                if (dgvKronikSorunlar.Columns["KronikSorunAciklama"] != null)
                    dgvKronikSorunlar.Columns["KronikSorunAciklama"].HeaderText = "Kronik Sorun Açýklamasý";
                if (dgvKronikSorunlar.Columns["KayitTarihi"] != null)
                {
                    dgvKronikSorunlar.Columns["KayitTarihi"].HeaderText = "Kayýt Tarihi";
                    dgvKronikSorunlar.Columns["KayitTarihi"].DefaultCellStyle.Format = "dd.MM.yyyy";
                }

                lblToplamKronikCihaz.Text = $"Toplam Kronik Cihaz: {kronikCihazlar.Count}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Kronik sorunlar listelenirken hata oluþtu: {ex.Message}",
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void TxtArama_TextChanged(object sender, EventArgs e)
        {
            LoadKronikSorunlar(txtArama.Text.Trim());
        }

        private void DgvKronikSorunlar_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var cihazId = (int)dgvKronikSorunlar.Rows[e.RowIndex].Cells["CihazID"].Value;
                var servisSayisi = dgvKronikSorunlar.Rows[e.RowIndex].Cells["ServisSayisi"].Value?.ToString();
                var kronikTipi = dgvKronikSorunlar.Rows[e.RowIndex].Cells["KronikTipi"].Value?.ToString();
                var kronikAciklama = dgvKronikSorunlar.Rows[e.RowIndex].Cells["KronikSorunAciklama"].Value?.ToString();
                var cihazBilgi = $"{dgvKronikSorunlar.Rows[e.RowIndex].Cells["Marka"].Value} " +
                                $"{dgvKronikSorunlar.Rows[e.RowIndex].Cells["Model"].Value}";

                var mesaj = $"Cihaz: {cihazBilgi}\n\n" +
                           $"Toplam Servis Sayýsý: {servisSayisi}\n\n" +
                           $"Kronik Tipi: {kronikTipi}\n\n" +
                           $"Kronik Sorun Açýklamasý:\n{kronikAciklama}\n\n" +
                           $"Detaylý bilgi için cihaz servis geçmiþini inceleyebilirsiniz.";

                MessageBox.Show(mesaj, "Kronik Sorun Detayý", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            db.Dispose();
            base.OnFormClosed(e);
        }
    }
}
