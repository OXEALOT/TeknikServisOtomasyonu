using System;
using System.Windows.Forms;
using System.Drawing;
using System.Linq;
using WinFormsApp1.Models;
using Microsoft.EntityFrameworkCore;

namespace WinFormsApp1
{
    public class OdemeDetayForm : Form
    {
        private readonly TeknikServisContext db = new TeknikServisContext();
        private readonly int odemeId;
        private Odeme odeme;

    public OdemeDetayForm(int odemeId)
        {
      this.odemeId = odemeId;
            InitializeOdemeDetayForm();
      }

 private void InitializeOdemeDetayForm()
        {
            this.Text = "Ödeme Detayı";
            this.Size = new Size(500, 600);
         this.StartPosition = FormStartPosition.CenterParent;
     this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
      this.MinimizeBox = false;
            this.BackColor = Color.White;
this.Padding = new Padding(20);

            LoadOdeme();

            if (odeme == null)
        {
                MessageBox.Show("Ödeme kaydı bulunamadı!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        this.Close();
     return;
       }

            // Başlık
            var lblBaslik = new Label
  {
    Text = $"Ödeme No: {odeme.OdemeID}",
       Font = new Font("Segoe UI", 16, FontStyle.Regular),
     AutoSize = true,
         Location = new Point(20, 20)
            };

            // Müşteri bilgileri
     var grpMusteri = CreateInfoGroup("Müşteri Bilgileri", 70, new[]
  {
         ("Ad Soyad:", $"{odeme.ServisKayit.Musteri.Ad} {odeme.ServisKayit.Musteri.Soyad}"),
           ("Telefon:", odeme.ServisKayit.Musteri.Telefon),
                ("E-posta:", odeme.ServisKayit.Musteri.Email)
            });

            // Servis bilgileri
   var grpServis = CreateInfoGroup("Servis Bilgileri", 200, new[]
 {
 ("Servis No:", odeme.ServisKayit.ServisID.ToString()),
                ("Cihaz:", $"{odeme.ServisKayit.Cihaz.Marka} {odeme.ServisKayit.Cihaz.Model}"),
 ("Toplam Tutar:", odeme.ServisKayit.ToplamTutar.ToString("C")),
  ("Kalan Tutar:", (odeme.ServisKayit.ToplamTutar - db.Odemeler.Where(o => o.ServisID == odeme.ServisKayit.ServisID).Sum(o => (decimal?)o.OdemeMiktari) ?? 0).ToString("C"))
        });

         // Ödeme bilgileri
            var grpOdeme = CreateInfoGroup("Ödeme Bilgileri", 330, new[]
        {
       ("Ödeme Tarihi:", odeme.OdemeTarihi.ToString("dd.MM.yyyy HH:mm")),
           ("Ödeme Türü:", odeme.OdemeTuru),
     ("Ödeme Miktarı:", odeme.OdemeMiktari.ToString("C")),
            ("Açıklama:", odeme.Aciklama ?? "-")
            });

            // Kapat butonu
            var btnKapat = new Button
    {
          Text = "Kapat",
    Size = new Size(120, 40),
      Location = new Point(340, 500),
      FlatStyle = FlatStyle.Flat,
   BackColor = Color.FromArgb(220, 220, 220),
        ForeColor = Color.Black,
           Font = new Font("Segoe UI", 10)
            };
       btnKapat.FlatAppearance.BorderSize = 0;
            btnKapat.Click += (s, e) => this.Close();

    // Yazdır butonu
    var btnYazdir = new Button
    {
                Text = "🖨️ Yazdır",
         Size = new Size(120, 40),
          Location = new Point(210, 500),
       FlatStyle = FlatStyle.Flat,
    BackColor = Color.FromArgb(52, 73, 94),
                ForeColor = Color.White,
      Font = new Font("Segoe UI", 10)
        };
  btnYazdir.FlatAppearance.BorderSize = 0;
       btnYazdir.Click += BtnYazdir_Click;

      // Kontrolleri forma ekle
     this.Controls.AddRange(new Control[]
   {
  lblBaslik,
    grpMusteri,
     grpServis,
                grpOdeme,
    btnYazdir,
            btnKapat
     });
        }

        private GroupBox CreateInfoGroup(string title, int top, (string Label, string Value)[] items)
 {
          var group = new GroupBox
            {
    Text = title,
       Location = new Point(20, top),
          Size = new Size(440, 30 + (items.Length * 30)),
             Font = new Font("Segoe UI", 10)
   };

            for (int i = 0; i < items.Length; i++)
      {
    var lbl = new Label
        {
        Text = items[i].Label,
       AutoSize = true,
            Location = new Point(20, 30 + (i * 30)),
   Font = new Font("Segoe UI", 10)
       };

      var val = new Label
     {
      Text = items[i].Value,
      AutoSize = true,
    Location = new Point(150, 30 + (i * 30)),
             Font = new Font("Segoe UI", 10)
         };

                group.Controls.AddRange(new Control[] { lbl, val });
     }

    return group;
     }

        private void LoadOdeme()
      {
      odeme = db.Odemeler
    .Include(o => o.ServisKayit)
        .ThenInclude(s => s.Musteri)
     .Include(o => o.ServisKayit.Cihaz)
        // .Include(o => o.ServisKayit.Odemeler) // Bu satırı kaldırın
        .FirstOrDefault(o => o.OdemeID == odemeId);
    }

        private void BtnYazdir_Click(object sender, EventArgs e)
        {
MessageBox.Show("Yazdırma özelliği yakında eklenecek.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}