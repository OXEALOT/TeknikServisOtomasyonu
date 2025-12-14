using System;
using System.Windows.Forms;
using System.Drawing;
using System.Linq;
using WinFormsApp1.Models;
using Microsoft.EntityFrameworkCore;
using WinFormsApp1.Helpers;

namespace WinFormsApp1
{
    public class ServisGuncelleForm : Form
    {
        private TeknikServisContext db = new TeknikServisContext();
        private readonly int servisId;
    private ServisKayit servisKayit;
private ComboBox cmbDurum;
        private TextBox txtYapilanIslem;
        private NumericUpDown nudTutar;

        public ServisGuncelleForm(int servisId)
        {
            this.servisId = servisId;
            InitializeServisGuncelleForm();
        }

        private bool EnsureConnection()
        {
            return DatabaseConnectionHelper.EnsureConnection(db, this);
        }

     private void InitializeServisGuncelleForm()
        {
            this.Text = "Servis Kaydý Güncelle";
            this.Size = new Size(500, 600);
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

            // Müþteri bilgisi
            var lblMusteri = new Label
            {
                Text = $"Müþteri: {servisKayit.Musteri.Ad} {servisKayit.Musteri.Soyad}",
      Font = new Font("Segoe UI", 10),
                AutoSize = true,
        Location = new Point(20, 60)
     };

     // Cihaz bilgisi
            var lblCihaz = new Label
            {
                Text = $"Cihaz: {servisKayit.Cihaz.Marka} {servisKayit.Cihaz.Model}",
          Font = new Font("Segoe UI", 10),
        AutoSize = true,
     Location = new Point(20, 90)
    };

   // Durum seçimi
       var lblDurum = new Label
            {
       Text = "Durum:",
         Font = new Font("Segoe UI", 10),
         AutoSize = true,
 Location = new Point(20, 130)
      };

   cmbDurum = new ComboBox
         {
        Location = new Point(120, 127),
     Size = new Size(150, 25),
    Font = new Font("Segoe UI", 10),
       DropDownStyle = ComboBoxStyle.DropDownList
            };
         cmbDurum.Items.AddRange(new object[] { "Beklemede", "Ýþlemde", "Tamamlandý", "Ýptal" });
       cmbDurum.Text = servisKayit.Durum;

         // Yapýlan iþlem
        var lblYapilanIslem = new Label
            {
     Text = "Yapýlan Ýþlem:",
     Font = new Font("Segoe UI", 10),
           AutoSize = true,
   Location = new Point(20, 170)
            };

    txtYapilanIslem = new TextBox
            {
                Location = new Point(20, 200),
                Size = new Size(440, 150),
Font = new Font("Segoe UI", 10),
       Multiline = true,
   Text = servisKayit.YapilanIslem
   };

         // Tutar
            var lblTutar = new Label
        {
    Text = "Tutar:",
  Font = new Font("Segoe UI", 10),
          AutoSize = true,
         Location = new Point(20, 370)
            };

  nudTutar = new NumericUpDown
  {
        Location = new Point(120, 368),
            Size = new Size(150, 25),
                Font = new Font("Segoe UI", 10),
           Maximum = 1000000,
       DecimalPlaces = 2,
       Value = servisKayit.ToplamTutar
            };

            // Güncelle butonu
       var btnGuncelle = new Button
  {
     Text = "Güncelle",
      Size = new Size(120, 40),
 Location = new Point(340, 500),
             FlatStyle = FlatStyle.Flat,
      BackColor = Color.FromArgb(52, 73, 94),
        ForeColor = Color.White,
                Font = new Font("Segoe UI", 10)
        };
      btnGuncelle.FlatAppearance.BorderSize = 0;
  btnGuncelle.Click += BtnGuncelle_Click;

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
      this.Controls.AddRange(new Control[]
    {
  lblBaslik,
        lblMusteri,
        lblCihaz,
         lblDurum,
 cmbDurum,
 lblYapilanIslem,
            txtYapilanIslem,
      lblTutar,
 nudTutar,
         btnGuncelle,
                btnIptal
            });
        }

        private void LoadServisKayit()
        {
            if (!EnsureConnection())
            {
                servisKayit = null;
                return;
            }

            try
            {
                servisKayit = db.ServisKayitlari
                    .Include(s => s.Musteri)
                    .Include(s => s.Cihaz)
                    .FirstOrDefault(s => s.ServisID == servisId);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Veritabaný baðlantý hatasý: {ex.Message}", "Baðlantý Hatasý",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                servisKayit = null;
            }
        }

        private void BtnGuncelle_Click(object sender, EventArgs e)
        {
            if (!EnsureConnection())
            {
                return;
            }

            try
            {
       servisKayit.Durum = cmbDurum.Text;
        servisKayit.YapilanIslem = txtYapilanIslem.Text;
 servisKayit.ToplamTutar = nudTutar.Value;

      if (cmbDurum.Text == "Tamamlandý" && !servisKayit.CikisTarihi.HasValue)
        {
         servisKayit.CikisTarihi = DateTime.Now;
    }

     db.SaveChanges();
  this.DialogResult = DialogResult.OK;
         this.Close();
       }
            catch (Exception ex)
            {
     MessageBox.Show($"Güncelleme sýrasýnda bir hata oluþtu: {ex.Message}", "Hata",
         MessageBoxButtons.OK, MessageBoxIcon.Error);
          }
        }
    }
}