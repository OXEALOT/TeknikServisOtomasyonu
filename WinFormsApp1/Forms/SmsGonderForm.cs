using System;
using System.Drawing;
using System.Windows.Forms;
using System.Linq;
using WinFormsApp1.Models;
using WinFormsApp1.Services;
using Microsoft.EntityFrameworkCore;

namespace WinFormsApp1
{
    public class SmsGonderForm : Form
    {
        private TeknikServisContext db = new TeknikServisContext();
        private InfobipSmsService smsService = new InfobipSmsService();
        
        private ComboBox cmbSmsType;
        private ComboBox cmbMusteri;
        private TextBox txtTelefon;
        private TextBox txtMesaj;
        private Button btnGonder;
        private Button btnTestBaglanti;
        private Label lblKarakterSayisi;
        private ProgressBar progressBar;
        private Label lblDurum;

        public SmsGonderForm()
        {
            InitializeSmsGonderForm();
        }

        private void InitializeSmsGonderForm()
        {
            this.Text = "SMS Gönder";
            this.Size = new Size(500, 550);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = Color.White;
            this.Padding = new Padding(20);

            var lblBaslik = new Label
            {
                Text = "?? SMS Gönder",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Color.FromArgb(52, 73, 94),
                AutoSize = true,
                Location = new Point(20, 20)
            };

            // SMS Tipi
            var lblSmsType = new Label
            {
                Text = "SMS Tipi:",
                Location = new Point(20, 70),
                AutoSize = true,
                Font = new Font("Segoe UI", 10)
            };

            cmbSmsType = new ComboBox
            {
                Location = new Point(150, 67),
                Size = new Size(300, 25),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 10)
            };
            cmbSmsType.Items.AddRange(new object[] 
            { 
                "Özel Mesaj", 
                "Servis Tamamlandý", 
                "Randevu Hatýrlatma", 
                "Ödeme Hatýrlatma",
                "Servis Durumu Güncelleme"
            });
            cmbSmsType.SelectedIndex = 0;
            cmbSmsType.SelectedIndexChanged += CmbSmsType_SelectedIndexChanged;

            // Müþteri Seçimi
            var lblMusteri = new Label
            {
                Text = "Müþteri:",
                Location = new Point(20, 110),
                AutoSize = true,
                Font = new Font("Segoe UI", 10)
            };

            cmbMusteri = new ComboBox
            {
                Location = new Point(150, 107),
                Size = new Size(300, 25),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 10)
            };
            cmbMusteri.SelectedIndexChanged += CmbMusteri_SelectedIndexChanged;

            // Telefon
            var lblTelefon = new Label
            {
                Text = "Telefon:",
                Location = new Point(20, 150),
                AutoSize = true,
                Font = new Font("Segoe UI", 10)
            };

            txtTelefon = new TextBox
            {
                Location = new Point(150, 147),
                Size = new Size(300, 25),
                Font = new Font("Segoe UI", 10),
                PlaceholderText = "05XX XXX XX XX"
            };

            // Mesaj
            var lblMesaj = new Label
            {
                Text = "Mesaj:",
                Location = new Point(20, 190),
                AutoSize = true,
                Font = new Font("Segoe UI", 10)
            };

            txtMesaj = new TextBox
            {
                Location = new Point(20, 215),
                Size = new Size(430, 150),
                Font = new Font("Segoe UI", 10),
                Multiline = true,
                ScrollBars = ScrollBars.Vertical,
                MaxLength = 918 // 6 SMS'lik maksimum uzunluk
            };
            txtMesaj.TextChanged += TxtMesaj_TextChanged;

            lblKarakterSayisi = new Label
            {
                Text = "0 / 160 karakter (1 SMS)",
                Location = new Point(20, 370),
                AutoSize = true,
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.Gray
            };

            // Progress Bar
            progressBar = new ProgressBar
            {
                Location = new Point(20, 400),
                Size = new Size(430, 10),
                Style = ProgressBarStyle.Marquee,
                Visible = false
            };

            lblDurum = new Label
            {
                Text = "",
                Location = new Point(20, 415),
                Size = new Size(430, 20),
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.Gray
            };

            // Butonlar
            btnTestBaglanti = new Button
            {
                Text = "?? Baðlantý Test",
                Location = new Point(20, 450),
                Size = new Size(130, 40),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(108, 117, 125),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10),
                Cursor = Cursors.Hand
            };
            btnTestBaglanti.FlatAppearance.BorderSize = 0;
            btnTestBaglanti.Click += BtnTestBaglanti_Click;

            btnGonder = new Button
            {
                Text = "?? SMS Gönder",
                Location = new Point(320, 450),
                Size = new Size(130, 40),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(46, 204, 113),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnGonder.FlatAppearance.BorderSize = 0;
            btnGonder.Click += BtnGonder_Click;

            var btnKapat = new Button
            {
                Text = "Kapat",
                Location = new Point(180, 450),
                Size = new Size(100, 40),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(220, 53, 69),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10),
                Cursor = Cursors.Hand
            };
            btnKapat.FlatAppearance.BorderSize = 0;
            btnKapat.Click += (s, e) => this.Close();

            this.Controls.AddRange(new Control[]
            {
                lblBaslik,
                lblSmsType, cmbSmsType,
                lblMusteri, cmbMusteri,
                lblTelefon, txtTelefon,
                lblMesaj, txtMesaj,
                lblKarakterSayisi,
                progressBar, lblDurum,
                btnTestBaglanti, btnGonder, btnKapat
            });

            LoadMusteriler();
        }

        private void LoadMusteriler()
        {
            try
            {
                var musteriler = db.Musteriler
                    .OrderBy(m => m.Ad)
                    .ThenBy(m => m.Soyad)
                    .Select(m => new { m.MusteriID, AdSoyad = m.Ad + " " + m.Soyad, m.Telefon })
                    .ToList();

                cmbMusteri.DataSource = musteriler;
                cmbMusteri.DisplayMember = "AdSoyad";
                cmbMusteri.ValueMember = "MusteriID";

                if (musteriler.Count > 0)
                {
                    txtTelefon.Text = musteriler[0].Telefon;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Müþteri listesi yüklenirken hata: {ex.Message}", 
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CmbMusteri_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbMusteri.SelectedValue != null)
            {
                var musteriId = (int)cmbMusteri.SelectedValue;
                var musteri = db.Musteriler.Find(musteriId);
                if (musteri != null)
                {
                    txtTelefon.Text = musteri.Telefon;
                }
            }
        }

        private void CmbSmsType_SelectedIndexChanged(object sender, EventArgs e)
        {
            var selectedType = cmbSmsType.SelectedItem?.ToString() ?? "";
            var musteriAdi = cmbMusteri.Text;

            switch (selectedType)
            {
                case "Servis Tamamlandý":
                    txtMesaj.Text = $"Sayýn {musteriAdi}, cihazýnýzýn servisi tamamlanmýþtýr. " +
                                   "Cihazýnýzý teslim almak için servisimize bekleriz. Teknik Servis";
                    break;
                case "Randevu Hatýrlatma":
                    txtMesaj.Text = $"Sayýn {musteriAdi}, yarýnki randevunuzu hatýrlatmak isteriz. " +
                                   "Teknik Servis";
                    break;
                case "Ödeme Hatýrlatma":
                    txtMesaj.Text = $"Sayýn {musteriAdi}, servis ücretinden kalan borcunuz bulunmaktadýr. " +
                                   "Ödeme için servisimize bekleriz. Teknik Servis";
                    break;
                case "Servis Durumu Güncelleme":
                    txtMesaj.Text = $"Sayýn {musteriAdi}, cihazýnýzýn servis durumu güncellendi. " +
                                   "Detaylar için servisimizi arayabilirsiniz. Teknik Servis";
                    break;
                default:
                    txtMesaj.Text = "";
                    break;
            }
        }

        private void TxtMesaj_TextChanged(object sender, EventArgs e)
        {
            var length = txtMesaj.Text.Length;
            var smsCount = length <= 160 ? 1 : (int)Math.Ceiling(length / 153.0);
            
            lblKarakterSayisi.Text = $"{length} / 160 karakter ({smsCount} SMS)";
            
            if (length > 160)
            {
                lblKarakterSayisi.ForeColor = Color.Orange;
            }
            else
            {
                lblKarakterSayisi.ForeColor = Color.Gray;
            }
        }

        private async void BtnTestBaglanti_Click(object sender, EventArgs e)
        {
            btnTestBaglanti.Enabled = false;
            progressBar.Visible = true;
            lblDurum.Text = "Baðlantý test ediliyor...";

            var result = await smsService.TestConnectionAsync();

            progressBar.Visible = false;
            btnTestBaglanti.Enabled = true;

            if (result.Success)
            {
                lblDurum.Text = "? " + result.Message;
                lblDurum.ForeColor = Color.Green;
            }
            else
            {
                lblDurum.Text = "? " + result.Message;
                lblDurum.ForeColor = Color.Red;
            }
        }

        private async void BtnGonder_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTelefon.Text))
            {
                MessageBox.Show("Lütfen telefon numarasý girin!", "Uyarý", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtMesaj.Text))
            {
                MessageBox.Show("Lütfen mesaj girin!", "Uyarý", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            btnGonder.Enabled = false;
            progressBar.Visible = true;
            lblDurum.Text = "SMS gönderiliyor...";

            var result = await smsService.SendSmsAsync(txtTelefon.Text, txtMesaj.Text);

            progressBar.Visible = false;
            btnGonder.Enabled = true;

            if (result.Success)
            {
                lblDurum.Text = "? " + result.Message;
                lblDurum.ForeColor = Color.Green;
                MessageBox.Show(result.Message, "Baþarýlý", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                lblDurum.Text = "? " + result.Message;
                lblDurum.ForeColor = Color.Red;
                MessageBox.Show(result.Message, "Hata", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            db.Dispose();
            base.OnFormClosed(e);
        }
    }
}
