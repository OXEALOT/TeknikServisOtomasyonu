using System;
using System.Windows.Forms;
using System.Linq;
using WinFormsApp1.Models;
using System.Drawing;

namespace WinFormsApp1
{
    public class YedekParcaForm : Form
    {
        private TeknikServisContext db = new TeknikServisContext();
        private DataGridView dgvParcalar;
        private TextBox txtParcaAdi, txtStokKodu, txtMarka, txtStokMiktari, txtBirimFiyat;

        public YedekParcaForm()
        {
            InitializeYedekParcaForm();
        }

        private void InitializeYedekParcaForm()
        {
            this.Text = "Yedek Parça Yönetimi";
            this.Size = new Size(950, 650);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.None;
            this.BackColor = Color.White;
            this.Padding = new Padding(20);

            var lblBaslik = new Label
            {
                Text = "Yedek Parça Yönetimi",
                Font = new Font("Segoe UI", 16, FontStyle.Regular),
                AutoSize = true,
                Location = new Point(20, 20)
            };

            // Yedek parça bilgi giriþi için kontroller
            var grpParca = new GroupBox
            {
                Text = "Yedek Parça Bilgileri",
                Location = new Point(20, 70),
                Size = new Size(320, 520),
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };

            var lblParcaAdi = CreateLabel("Parça Adý:", 30);
            txtParcaAdi = new TextBox
            {
                Location = new Point(120, 30),
                Size = new Size(170, 25),
                Font = new Font("Segoe UI", 10)
            };

            var lblStokKodu = CreateLabel("Stok Kodu:", 70);
            txtStokKodu = new TextBox
            {
                Location = new Point(120, 70),
                Size = new Size(170, 25),
                Font = new Font("Segoe UI", 10)
            };

            var lblMarka = CreateLabel("Marka:", 110);
            txtMarka = new TextBox
            {
                Location = new Point(120, 110),
                Size = new Size(170, 25),
                Font = new Font("Segoe UI", 10)
            };

            var lblStokMiktari = CreateLabel("Stok Miktarý:", 150);
            txtStokMiktari = new TextBox
            {
                Location = new Point(120, 150),
                Size = new Size(170, 25),
                Font = new Font("Segoe UI", 10)
            };

            var lblBirimFiyat = CreateLabel("Birim Fiyat:", 190);
            txtBirimFiyat = new TextBox
            {
                Location = new Point(120, 190),
                Size = new Size(170, 25),
                Font = new Font("Segoe UI", 10)
            };

            // Butonlar
            var btnEkle = new Button
            {
                Text = "Ekle",
                Location = new Point(20, 240),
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
                Location = new Point(115, 240),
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
                Location = new Point(210, 240),
                Size = new Size(80, 35),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(220, 53, 69),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10),
                Cursor = Cursors.Hand
            };
            btnSil.FlatAppearance.BorderSize = 0;
            btnSil.Click += BtnSil_Click;

            // DataGridView
            dgvParcalar = new DataGridView
            {
                Location = new Point(360, 70),
                Size = new Size(550, 520),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                RowHeadersVisible = false,
                AllowUserToAddRows = false,
                Font = new Font("Segoe UI", 10)
            };
            dgvParcalar.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvParcalar.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(52, 73, 94);
            dgvParcalar.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvParcalar.ColumnHeadersHeight = 40;
            dgvParcalar.SelectionChanged += DgvParcalar_SelectionChanged;

            // Kontrolleri gruba ekle
            grpParca.Controls.AddRange(new Control[]
            {
                lblParcaAdi, txtParcaAdi,
                lblStokKodu, txtStokKodu,
                lblMarka, txtMarka,
                lblStokMiktari, txtStokMiktari,
                lblBirimFiyat, txtBirimFiyat,
                btnEkle, btnGuncelle, btnSil
            });

            // Kontrolleri forma ekle
            this.Controls.AddRange(new Control[] { lblBaslik, grpParca, dgvParcalar });

            // Parçalarý yükle
            LoadParcalar();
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

        private void LoadParcalar()
        {
            var parcalar = db.YedekParcalar.ToList();
            dgvParcalar.DataSource = parcalar;
        }

        private void BtnEkle_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtStokMiktari.Text, out int stokMiktari) ||
                !decimal.TryParse(txtBirimFiyat.Text, out decimal birimFiyat))
            {
                MessageBox.Show("Lütfen geçerli sayýsal deðerler girin!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var yedekParca = new YedekParca
            {
                ParcaAdi = txtParcaAdi.Text,
                StokKodu = txtStokKodu.Text,
                Marka = txtMarka.Text,
                StokMiktari = stokMiktari,
                BirimFiyat = birimFiyat
            };

            db.YedekParcalar.Add(yedekParca);
            db.SaveChanges();
            LoadParcalar();
            MessageBox.Show("Yedek parça baþarýyla eklendi.");
        }

        private void BtnGuncelle_Click(object sender, EventArgs e)
        {
            if (dgvParcalar.SelectedRows.Count == 0) return;

            var parcaId = (int)dgvParcalar.SelectedRows[0].Cells["ParcaID"].Value;
            var parca = db.YedekParcalar.Find(parcaId);

            if (parca != null)
            {
                if (!int.TryParse(txtStokMiktari.Text, out int stokMiktari) ||
                    !decimal.TryParse(txtBirimFiyat.Text, out decimal birimFiyat))
                {
                    MessageBox.Show("Lütfen geçerli sayýsal deðerler girin!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                parca.ParcaAdi = txtParcaAdi.Text;
                parca.StokKodu = txtStokKodu.Text;
                parca.Marka = txtMarka.Text;
                parca.StokMiktari = stokMiktari;
                parca.BirimFiyat = birimFiyat;

                db.SaveChanges();
                LoadParcalar();
                MessageBox.Show("Yedek parça baþarýyla güncellendi.");
            }
        }

        private void BtnSil_Click(object sender, EventArgs e)
        {
            if (dgvParcalar.SelectedRows.Count == 0) return;

            if (MessageBox.Show("Seçili yedek parçayý silmek istediðinize emin misiniz?", "Onay",
                MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                var parcaId = (int)dgvParcalar.SelectedRows[0].Cells["ParcaID"].Value;
                var parca = db.YedekParcalar.Find(parcaId);

                if (parca != null)
                {
                    db.YedekParcalar.Remove(parca);
                    db.SaveChanges();
                    LoadParcalar();
                    MessageBox.Show("Yedek parça baþarýyla silindi.");
                }
            }
        }

        private void DgvParcalar_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvParcalar.SelectedRows.Count > 0)
            {
                var parca = dgvParcalar.SelectedRows[0].DataBoundItem as YedekParca;
                if (parca != null)
                {
                    txtParcaAdi.Text = parca.ParcaAdi;
                    txtStokKodu.Text = parca.StokKodu;
                    txtMarka.Text = parca.Marka;
                    txtStokMiktari.Text = parca.StokMiktari.ToString();
                    txtBirimFiyat.Text = parca.BirimFiyat.ToString();
                }
            }
        }
    }
}
