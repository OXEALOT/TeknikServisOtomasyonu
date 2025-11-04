using System;
using System.Windows.Forms;
using System.Drawing;
using System.Linq;
using WinFormsApp1.Models;
using Microsoft.EntityFrameworkCore;

namespace WinFormsApp1
{
    public class ServisDetayForm : Form
 {
    private TeknikServisContext db = new TeknikServisContext();
        private readonly int servisId;
        private ServisKayit servisKayit;

        public ServisDetayForm(int servisId)
     {
    this.servisId = servisId;
            InitializeServisDetayForm();
        }

     private void InitializeServisDetayForm()
        {
            this.Text = "Servis Detayý";
            this.Size = new Size(800, 700);
      this.StartPosition = FormStartPosition.CenterParent;
     this.FormBorderStyle = FormBorderStyle.FixedDialog;
   this.MaximizeBox = false;
  this.MinimizeBox = false;
          this.BackColor = Color.White;
        this.Padding = new Padding(20);

            LoadServisKayit();

if (servisKayit == null)
          {
         MessageBox.Show("Servis kaydý bulunamadý!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
       this.Close();
         return;
       }

 // Baþlýk
   var lblBaslik = new Label
            {
       Text = $"Servis No: {servisKayit.ServisID}",
                Font = new Font("Segoe UI", 16, FontStyle.Regular),
   AutoSize = true,
            Location = new Point(20, 20)
};

       // Durum etiketi
            var lblDurum = new Label
{
                Text = servisKayit.Durum,
       AutoSize = true,
          Location = new Point(650, 25),
         Font = new Font("Segoe UI", 12),
     Padding = new Padding(10, 5, 10, 5)
            };
      
            // Duruma göre renk ayarla
        switch (servisKayit.Durum.ToLower())
            {
             case "beklemede":
          lblDurum.BackColor = Color.FromArgb(255, 241, 184);
         lblDurum.ForeColor = Color.FromArgb(146, 111, 12);
        break;
      case "iþlemde":
         lblDurum.BackColor = Color.FromArgb(186, 210, 253);
               lblDurum.ForeColor = Color.FromArgb(36, 97, 255);
        break;
      case "tamamlandý":
          lblDurum.BackColor = Color.FromArgb(187, 247, 208);
            lblDurum.ForeColor = Color.FromArgb(21, 128, 61);
    break;
            }

            // Bilgi gruplarý
        var grpMusteri = CreateInfoGroup("Müþteri Bilgileri", 70, new[]
   {
       ("Ad Soyad:", $"{servisKayit.Musteri.Ad} {servisKayit.Musteri.Soyad}"),
              ("Telefon:", servisKayit.Musteri.Telefon),
       ("E-posta:", servisKayit.Musteri.Email)
      });

            var grpCihaz = CreateInfoGroup("Cihaz Bilgileri", 200, new[]
 {
       ("Marka:", servisKayit.Cihaz.Marka),
         ("Model:", servisKayit.Cihaz.Model),
       ("Seri No:", servisKayit.Cihaz.SeriNo)
  });

            var grpServis = CreateInfoGroup("Servis Bilgileri", 330, new[]
{
         ("Giriþ Tarihi:", servisKayit.GirisTarihi.ToString("dd.MM.yyyy HH:mm")),
      ("Teknisyen:", $"{servisKayit.Personel.Ad} {servisKayit.Personel.Soyad}"),
      ("Arýza Tanýmý:", servisKayit.ArizaTanimi),
          ("Yapýlan Ýþlem:", servisKayit.YapilanIslem ?? "-"),
    ("Toplam Tutar:", servisKayit.ToplamTutar.ToString("C"))
         });

      // Güncelle butonu
      var btnGuncelle = new Button
   {
       Text = "Güncelle",
          Size = new Size(120, 40),
     Location = new Point(650, 600),
                FlatStyle = FlatStyle.Flat,
             BackColor = Color.FromArgb(52, 73, 94),
       ForeColor = Color.White,
      Font = new Font("Segoe UI", 10)
            };
btnGuncelle.FlatAppearance.BorderSize = 0;
  btnGuncelle.Click += BtnGuncelle_Click;

            // Kontrolleri forma ekle
            this.Controls.AddRange(new Control[] 
            { 
      lblBaslik, 
        lblDurum,
                grpMusteri,
  grpCihaz,
   grpServis,
                btnGuncelle 
});
        }

      private GroupBox CreateInfoGroup(string title, int top, (string Label, string Value)[] items)
        {
        var group = new GroupBox
            {
             Text = title,
           Location = new Point(20, top),
                Size = new Size(740, 30 + (items.Length * 30)),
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

     private void LoadServisKayit()
        {
            servisKayit = db.ServisKayitlari
   .Include(s => s.Musteri)
    .Include(s => s.Cihaz)
          .Include(s => s.Personel)
    .FirstOrDefault(s => s.ServisID == servisId);
   }

        private void BtnGuncelle_Click(object sender, EventArgs e)
        {
     // Güncelleme formunu aç
            var updateForm = new ServisGuncelleForm(servisId);
    if (updateForm.ShowDialog() == DialogResult.OK)
          {
              LoadServisKayit();
   this.Close();
       }
        }
    }
}