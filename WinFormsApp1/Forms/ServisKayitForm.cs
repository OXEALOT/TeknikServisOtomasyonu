using System;
using System.Windows.Forms;
using System.Drawing;
using System.Linq;
using WinFormsApp1.Models;
using Microsoft.EntityFrameworkCore;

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
            this.Text = "Yeni Servis Kaydı";
   this.Size = new Size(600, 700);
        this.StartPosition = FormStartPosition.CenterParent;
      this.FormBorderStyle = FormBorderStyle.FixedDialog;
     this.MaximizeBox = false;
 this.MinimizeBox = false;
            this.BackColor = Color.White;
   this.Padding = new Padding(20);

        var lblBaslik = new Label
            {
    Text = "Yeni Servis Kaydı",
      Font = new Font("Segoe UI", 16, FontStyle.Regular),
       AutoSize = true,
       Location = new Point(20, 20)
            };

   // Müşteri seçimi
            var lblMusteri = CreateLabel("Müşteri:", 70);
            cmbMusteri = CreateComboBox(70);
          var btnYeniMusteri = CreateIconButton("➕", 70);
            btnYeniMusteri.Click += (s, e) => { /* Yeni müşteri formu */ };

            // Cihaz seçimi
            var lblCihaz = CreateLabel("Cihaz:", 120);
            cmbCihaz = CreateComboBox(120);
            var btnYeniCihaz = CreateIconButton("➕", 120);
            btnYeniCihaz.Click += (s, e) => { /* Yeni cihaz formu */ };

            // Teknisyen seçimi
            var lblTeknisyen = CreateLabel("Teknisyen:", 170);
    cmbTeknisyen = CreateComboBox(170);

// Arıza tanımı
        var lblArizaTanimi = CreateLabel("Arıza Tanımı:", 220);
            txtArizaTanimi = new TextBox
            {
     Location = new Point(150, 220),
     Size = new Size(400, 100),
      Multiline = true,
    Font = new Font("Segoe UI", 10)
          };

            // Yapılan işlem
   var lblYapilanIslem = CreateLabel("Yapılan İşlem:", 330);
        txtYapilanIslem = new TextBox
            {
        Location = new Point(150, 330),
                Size = new Size(400, 100),
       Multiline = true,
       Font = new Font("Segoe UI", 10)
};

        // Durum
        var lblDurum = CreateLabel("Durum:", 440);
        cmbDurum = CreateComboBox(440);
            cmbDurum.Items.AddRange(new object[] { "Beklemede", "İşlemde", "Tamamlandı", "İptal" });

            // Tutar
            var lblTutar = CreateLabel("Tutar:", 490);
      nudTutar = new NumericUpDown
    {
        Location = new Point(150, 490),
             Size = new Size(150, 25),
    Font = new Font("Segoe UI", 10),
 Maximum = 1000000,
    DecimalPlaces = 2
         };

   // Kaydet butonu
     var btnKaydet = new Button
     {
    Text = "Kaydet",
       Size = new Size(120, 40),
      Location = new Point(430, 580),
           FlatStyle = FlatStyle.Flat,
    BackColor = Color.FromArgb(52, 73, 94),
         ForeColor = Color.White,
          Font = new Font("Segoe UI", 10)
   };
      btnKaydet.FlatAppearance.BorderSize = 0;
    btnKaydet.Click += BtnKaydet_Click;

        // İptal butonu
            var btnIptal = new Button
  {
       Text = "İptal",
              Size = new Size(120, 40),
     Location = new Point(300, 580),
  FlatStyle = FlatStyle.Flat,
        BackColor = Color.FromArgb(220, 220, 220),
    ForeColor = Color.Black,
                Font = new Font("Segoe UI", 10)
          };
            btnIptal.FlatAppearance.BorderSize = 0;
            btnIptal.Click += (s, e) => this.Close();

   // Kontrolleri forma ekle
            this.Controls.AddRange(new Control[] {
       lblBaslik,
      lblMusteri, cmbMusteri, btnYeniMusteri,
    lblCihaz, cmbCihaz, btnYeniCihaz,
      lblTeknisyen, cmbTeknisyen,
                lblArizaTanimi, txtArizaTanimi,
                lblYapilanIslem, txtYapilanIslem,
                lblDurum, cmbDurum,
    lblTutar, nudTutar,
    btnKaydet, btnIptal
            });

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

        private ComboBox CreateComboBox(int top)
  {
            return new ComboBox
            {
     Location = new Point(150, top),
    Size = new Size(350, 25),
 Font = new Font("Segoe UI", 10),
   DropDownStyle = ComboBoxStyle.DropDownList
          };
     }

      private Button CreateIconButton(string text, int top)
 {
            var btn = new Button
   {
                Text = text,
 Location = new Point(510, top),
         Size = new Size(40, 25),
    FlatStyle = FlatStyle.Flat,
        BackColor = Color.FromArgb(52, 73, 94),
    ForeColor = Color.White,
            Font = new Font("Segoe UI", 10)
            };
    btn.FlatAppearance.BorderSize = 0;
         return btn;
   }

private void LoadComboBoxes()
 {
   // Müşterileri yükle
            var musteriler = db.Musteriler
  .Select(m => new { m.MusteriID, AdSoyad = m.Ad + " " + m.Soyad })
      .ToList();
            cmbMusteri.DataSource = musteriler;
            cmbMusteri.DisplayMember = "AdSoyad";
    cmbMusteri.ValueMember = "MusteriID";

            // Müşteri seçildiğinde cihazları yükle
         cmbMusteri.SelectedIndexChanged += (s, e) =>
            {
  if (cmbMusteri.SelectedValue != null)
        {
   var musteriId = (int)cmbMusteri.SelectedValue;
             var cihazlar = db.Cihazlar
    .Where(c => c.MusteriID == musteriId)
   .Select(c => new { c.CihazID, Bilgi = c.Marka + " " + c.Model + " (" + c.SeriNo + ")" })
          .ToList();
       cmbCihaz.DataSource = cihazlar;
         cmbCihaz.DisplayMember = "Bilgi";
              cmbCihaz.ValueMember = "CihazID";
                }
       };

      // Teknisyenleri yükle
  var teknisyenler = db.Personel
        .Where(p => p.Pozisyon == "Teknisyen" && p.AktifMi)
      .Select(p => new { p.PersonelID, AdSoyad = p.Ad + " " + p.Soyad })
       .ToList();
      cmbTeknisyen.DataSource = teknisyenler;
cmbTeknisyen.DisplayMember = "AdSoyad";
   cmbTeknisyen.ValueMember = "PersonelID";
        }

        private void BtnKaydet_Click(object sender, EventArgs e)
        {
            if (cmbMusteri.SelectedValue == null || cmbCihaz.SelectedValue == null ||
cmbTeknisyen.SelectedValue == null || string.IsNullOrWhiteSpace(txtArizaTanimi.Text))
  {
          MessageBox.Show("Lütfen tüm zorunlu alanları doldurun!", "Uyarı",
         MessageBoxButtons.OK, MessageBoxIcon.Warning);
           return;
        }

   try
            {
                var servisKayit = new ServisKayit
          {
   MusteriID = (int)cmbMusteri.SelectedValue,
           CihazID = (int)cmbCihaz.SelectedValue,
 PersonelID = (int)cmbTeknisyen.SelectedValue,
      ArizaTanimi = txtArizaTanimi.Text,
           YapilanIslem = txtYapilanIslem.Text,
  Durum = cmbDurum.Text,
      ToplamTutar = nudTutar.Value,
        GirisTarihi = DateTime.Now
           };

       db.ServisKayitlari.Add(servisKayit);
          db.SaveChanges();

                MessageBox.Show("Servis kaydı başarıyla oluşturuldu.", "Bilgi",
          MessageBoxButtons.OK, MessageBoxIcon.Information);
         this.DialogResult = DialogResult.OK;
      this.Close();
            }
            catch (Exception ex)
       {
 MessageBox.Show($"Kayıt oluşturulurken bir hata oluştu: {ex.Message}", "Hata",
             MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}