using System;
using System.Windows.Forms;
using System.Drawing;
using System.Linq;
using WinFormsApp1.Models;
using WinFormsApp1.Helpers;

namespace WinFormsApp1
{
    public class MusteriDetayForm : Form
    {
        private TeknikServisContext db = new TeknikServisContext();
        private readonly int? musteriId;
        private TextBox txtAd, txtSoyad, txtTelefon, txtEmail, txtAdres, txtSehir;

        public MusteriDetayForm(int? musteriId = null)
        {
      this.musteriId = musteriId;
  InitializeMusteriDetayForm();
   }

        private void InitializeMusteriDetayForm()
        {
            this.Text = musteriId.HasValue ? "Müþteri Düzenle" : "Yeni Müþteri";
        this.Size = new Size(500, 600);
      this.StartPosition = FormStartPosition.CenterParent;
     this.FormBorderStyle = FormBorderStyle.FixedDialog;
 this.MaximizeBox = false;
 this.MinimizeBox = false;
   this.BackColor = Color.White;
            this.Padding = new Padding(20);

  // Baþlýk
      var lblBaslik = new Label
      {
           Text = musteriId.HasValue ? "Müþteri Düzenle" : "Yeni Müþteri",
  Font = new Font("Segoe UI", 16, FontStyle.Regular),
      AutoSize = true,
         Location = new Point(20, 20)
       };

            // Müþteri bilgileri
        var grpBilgiler = new GroupBox
            {
       Text = "Müþteri Bilgileri",
     Location = new Point(20, 60),
       Size = new Size(440, 420),
Font = new Font("Segoe UI", 10)
         };

            var y = 30;
            // Ad
            var lblAd = CreateLabel("Ad:", y);
 txtAd = CreateTextBox(y);

            // Soyad
            y += 50;
 var lblSoyad = CreateLabel("Soyad:", y);
     txtSoyad = CreateTextBox(y);

         // Telefon
            y += 50;
            var lblTelefon = CreateLabel("Telefon:", y);
    txtTelefon = CreateTextBox(y);

      // Email
       y += 50;
            var lblEmail = CreateLabel("E-posta:", y);
txtEmail = CreateTextBox(y);

  // Adres
            y += 50;
    var lblAdres = CreateLabel("Adres:", y);
 txtAdres = CreateTextBox(y, 80, true);

            // Þehir
     y += 100;
  var lblSehir = CreateLabel("Þehir:", y);
            txtSehir = CreateTextBox(y);

      grpBilgiler.Controls.AddRange(new Control[]
       {
   lblAd, txtAd,
                lblSoyad, txtSoyad,
 lblTelefon, txtTelefon,
                lblEmail, txtEmail,
                lblAdres, txtAdres,
            lblSehir, txtSehir
         });

   // Kaydet butonu
     var btnKaydet = new Button
  {
                Text = "Kaydet",
    Size = new Size(120, 40),
          Location = new Point(340, 500),
                FlatStyle = FlatStyle.Flat,
      BackColor = Color.FromArgb(52, 73, 94),
      ForeColor = Color.White,
        Font = new Font("Segoe UI", 10)
};
            btnKaydet.FlatAppearance.BorderSize = 0;
            btnKaydet.Click += BtnKaydet_Click;

 // Ýptal butonu
      var btnIptal = new Button
     {
    Text = "Ýptal",
       Size = new Size(120, 40),
          Location = new Point(210, 500),
       FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(220, 220, 220),
    ForeColor = Color.Black,
    Font = new Font("Segoe UI", 10)
 };
     btnIptal.FlatAppearance.BorderSize = 0;
btnIptal.Click += (s, e) => this.Close();

            // Kontrolleri forma ekle
this.Controls.AddRange(new Control[] { lblBaslik, grpBilgiler, btnKaydet, btnIptal });

 if (musteriId.HasValue)
       {
     LoadMusteri();
          }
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

        private TextBox CreateTextBox(int top, int height = 25, bool multiline = false)
        {
  return new TextBox
      {
          Location = new Point(120, top),
            Size = new Size(290, height),
        Font = new Font("Segoe UI", 10),
     Multiline = multiline
            };
        }

        private void LoadMusteri()
        {
         var musteri = db.Musteriler.Find(musteriId);
            if (musteri != null)
     {
         txtAd.Text = musteri.Ad;
     txtSoyad.Text = musteri.Soyad;
    txtTelefon.Text = musteri.Telefon;
   txtEmail.Text = musteri.Email;
        txtAdres.Text = musteri.Adres;
    txtSehir.Text = musteri.Sehir;
            }
        }

   private void BtnKaydet_Click(object sender, EventArgs e)
        {
      if (string.IsNullOrWhiteSpace(txtAd.Text) || string.IsNullOrWhiteSpace(txtSoyad.Text))
    {
            MessageBox.Show("Lütfen ad ve soyad alanlarýný doldurun!", "Uyarý",
  MessageBoxButtons.OK, MessageBoxIcon.Warning);
          return;
          }

 try
         {
              if (musteriId.HasValue)
                {
          // Mevcut müþteriyi güncelle
             var musteri = db.Musteriler.Find(musteriId);
        if (musteri != null)
            {
           musteri.Ad = txtAd.Text;
    musteri.Soyad = txtSoyad.Text;
        musteri.Telefon = txtTelefon.Text;
   musteri.Email = txtEmail.Text;
     musteri.Adres = txtAdres.Text;
            musteri.Sehir = txtSehir.Text;
        }
  }
          else
    {
 // Yeni müþteri ekle
             var musteri = new Musteri
              {
       Ad = txtAd.Text,
Soyad = txtSoyad.Text,
        Telefon = txtTelefon.Text,
         Email = txtEmail.Text,
    Adres = txtAdres.Text,
      Sehir = txtSehir.Text,
               KayitTarihi = DateTime.Now
          };
        db.Musteriler.Add(musteri);
      }

     db.SaveChanges();
                
                // Diðer formlara bildirim gönder
                DataChangedEventManager.OnMusteriDataChanged();
                
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
   catch (Exception ex)
   {
                MessageBox.Show($"Kayýt iþlemi sýrasýnda bir hata oluþtu: {ex.Message}", "Hata",
         MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}