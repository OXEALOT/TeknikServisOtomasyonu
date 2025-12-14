using System;
using System.Windows.Forms;
using System.Linq;
using WinFormsApp1.Models;
using System.Drawing;

namespace WinFormsApp1
{
    public class PersonelForm : Form
    {
        private TeknikServisContext db = new TeknikServisContext();
        private DataGridView dgvPersonel;
        private TextBox txtAd, txtSoyad, txtTelefon, txtEmail, txtPozisyon, txtKullaniciAdi, txtSifre;
        private CheckBox chkAktif;

        public PersonelForm()
        {
            InitializePersonelForm();
        }

        private void InitializePersonelForm()
        {
            this.Text = "Personel Yönetimi";
            this.Size = new Size(1100, 700);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.None;
            this.BackColor = Color.White;
            this.Padding = new Padding(20);

            var lblBaslik = new Label
            {
                Text = "Personel Yönetimi",
                Font = new Font("Segoe UI", 16, FontStyle.Regular),
                AutoSize = true,
                Location = new Point(20, 20)
            };

            // Personel bilgi giriþi için kontroller
            var grpPersonel = new GroupBox
            {
                Text = "Personel Bilgileri",
                Location = new Point(20, 70),
                Size = new Size(320, 570),
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };

            var lblAd = CreateLabel("Ad:", 30);
            txtAd = new TextBox
            {
                Location = new Point(130, 30),
                Size = new Size(170, 25),
                Font = new Font("Segoe UI", 10)
            };

            var lblSoyad = CreateLabel("Soyad:", 70);
            txtSoyad = new TextBox
            {
                Location = new Point(130, 70),
                Size = new Size(170, 25),
                Font = new Font("Segoe UI", 10)
            };

            var lblTelefon = CreateLabel("Telefon:", 110);
            txtTelefon = new TextBox
            {
                Location = new Point(130, 110),
                Size = new Size(170, 25),
                Font = new Font("Segoe UI", 10)
            };

            var lblEmail = CreateLabel("Email:", 150);
            txtEmail = new TextBox
            {
                Location = new Point(130, 150),
                Size = new Size(170, 25),
                Font = new Font("Segoe UI", 10)
            };

            var lblPozisyon = CreateLabel("Pozisyon:", 190);
            txtPozisyon = new TextBox
            {
                Location = new Point(130, 190),
                Size = new Size(170, 25),
                Font = new Font("Segoe UI", 10)
            };

            var lblKullaniciAdi = CreateLabel("Kullanýcý Adý:", 230);
            txtKullaniciAdi = new TextBox
            {
                Location = new Point(130, 230),
                Size = new Size(170, 25),
                Font = new Font("Segoe UI", 10)
            };

            var lblSifre = CreateLabel("Þifre:", 270);
            txtSifre = new TextBox
            {
                Location = new Point(130, 270),
                Size = new Size(170, 25),
                Font = new Font("Segoe UI", 10),
                PasswordChar = '*'
            };

            chkAktif = new CheckBox
            {
                Text = "Aktif",
                Location = new Point(130, 310),
                Checked = true,
                Font = new Font("Segoe UI", 10)
            };

            // Butonlar
            var btnEkle = new Button
            {
                Text = "Ekle",
                Location = new Point(20, 360),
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
                Location = new Point(120, 360),
                Size = new Size(90, 35),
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
                Location = new Point(220, 360),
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
            dgvPersonel = new DataGridView
            {
                Location = new Point(360, 70),
                Size = new Size(700, 570),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                RowHeadersVisible = false,
                AllowUserToAddRows = false,
                Font = new Font("Segoe UI", 10)
            };
            dgvPersonel.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvPersonel.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(52, 73, 94);
            dgvPersonel.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvPersonel.ColumnHeadersHeight = 40;
            dgvPersonel.SelectionChanged += DgvPersonel_SelectionChanged;

            // Kontrolleri gruba ekle
            grpPersonel.Controls.AddRange(new Control[]
            {
                lblAd, txtAd,
                lblSoyad, txtSoyad,
                lblTelefon, txtTelefon,
                lblEmail, txtEmail,
                lblPozisyon, txtPozisyon,
                lblKullaniciAdi, txtKullaniciAdi,
                lblSifre, txtSifre,
                chkAktif,
                btnEkle, btnGuncelle, btnSil
            });

            // Kontrolleri forma ekle
            this.Controls.AddRange(new Control[] { lblBaslik, grpPersonel, dgvPersonel });

            // Personel listesini yükle
            LoadPersonel();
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

        private void LoadPersonel()
        {
            var personel = db.Personel.Select(p => new
            {
                p.PersonelID,
                p.Ad,
                p.Soyad,
                p.Telefon,
                p.Email,
                p.Pozisyon,
                p.KullaniciAdi,
                p.AktifMi,
                p.KayitTarihi
            }).ToList();

            dgvPersonel.DataSource = personel;
            if (dgvPersonel.Columns.Contains("Sifre"))
                dgvPersonel.Columns["Sifre"].Visible = false;
        }

        private void BtnEkle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAd.Text) ||
                string.IsNullOrWhiteSpace(txtSoyad.Text) ||
                string.IsNullOrWhiteSpace(txtKullaniciAdi.Text) ||
                string.IsNullOrWhiteSpace(txtSifre.Text))
            {
                MessageBox.Show("Lütfen gerekli alanlarý doldurun!", "Uyarý", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var personel = new Personel
            {
                Ad = txtAd.Text,
                Soyad = txtSoyad.Text,
                Telefon = txtTelefon.Text,
                Email = txtEmail.Text,
                Pozisyon = txtPozisyon.Text,
                KullaniciAdi = txtKullaniciAdi.Text,
                Sifre = txtSifre.Text,
                AktifMi = chkAktif.Checked,
                KayitTarihi = DateTime.Now
            };

            db.Personel.Add(personel);
            db.SaveChanges();
            LoadPersonel();
            MessageBox.Show("Personel baþarýyla eklendi.");
        }

        private void BtnGuncelle_Click(object sender, EventArgs e)
        {
            if (dgvPersonel.SelectedRows.Count == 0) return;

            var personelId = (int)dgvPersonel.SelectedRows[0].Cells["PersonelID"].Value;
            var personel = db.Personel.Find(personelId);

            if (personel != null)
            {
                personel.Ad = txtAd.Text;
                personel.Soyad = txtSoyad.Text;
                personel.Telefon = txtTelefon.Text;
                personel.Email = txtEmail.Text;
                personel.Pozisyon = txtPozisyon.Text;
                personel.KullaniciAdi = txtKullaniciAdi.Text;
                if (!string.IsNullOrWhiteSpace(txtSifre.Text))
                    personel.Sifre = txtSifre.Text;
                personel.AktifMi = chkAktif.Checked;

                db.SaveChanges();
                LoadPersonel();
                MessageBox.Show("Personel baþarýyla güncellendi.");
            }
        }

        private void BtnSil_Click(object sender, EventArgs e)
        {
            if (dgvPersonel.SelectedRows.Count == 0) return;

            if (MessageBox.Show("Seçili personeli silmek istediðinize emin misiniz?", "Onay",
                MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                var personelId = (int)dgvPersonel.SelectedRows[0].Cells["PersonelID"].Value;
                var personel = db.Personel.Find(personelId);

                if (personel != null)
                {
                    db.Personel.Remove(personel);
                    db.SaveChanges();
                    LoadPersonel();
                    MessageBox.Show("Personel baþarýyla silindi.");
                }
            }
        }

        private void DgvPersonel_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvPersonel.SelectedRows.Count > 0)
            {
                var personelId = (int)dgvPersonel.SelectedRows[0].Cells["PersonelID"].Value;
                var personel = db.Personel.Find(personelId);

                if (personel != null)
                {
                    txtAd.Text = personel.Ad;
                    txtSoyad.Text = personel.Soyad;
                    txtTelefon.Text = personel.Telefon;
                    txtEmail.Text = personel.Email;
                    txtPozisyon.Text = personel.Pozisyon;
                    txtKullaniciAdi.Text = personel.KullaniciAdi;
                    chkAktif.Checked = personel.AktifMi;
                    txtSifre.Text = ""; // Güvenlik için þifreyi gösterme
                }
            }
        }
    }
}
