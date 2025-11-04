using System;
using System.Windows.Forms;
using System.Linq;
using WinFormsApp1.Models;
using System.Drawing;

namespace WinFormsApp1
{
    public partial class MusteriForm : Form
    {
   private TeknikServisContext db = new TeknikServisContext();
        private DataGridView dgvMusteriler;

     public MusteriForm()
    {
  InitializeMusteriForm();
    }

        private void InitializeMusteriForm()
     {
       this.Text = "Müþteri Ýþlemleri";
            this.Size = new Size(1000, 600);
      this.StartPosition = FormStartPosition.CenterScreen;

            // Müþteri bilgi giriþi için kontroller
            var grpMusteri = new GroupBox
            {
    Text = "Müþteri Bilgileri",
       Location = new Point(20, 20),
      Size = new Size(300, 400)
  };

            var lblAd = new Label { Text = "Ad:", Location = new Point(20, 30), AutoSize = true };
            var txtAd = new TextBox
    {
  Name = "txtAd",
            Location = new Point(120, 27),
 Size = new Size(150, 20)
            };

     var lblSoyad = new Label { Text = "Soyad:", Location = new Point(20, 60), AutoSize = true };
            var txtSoyad = new TextBox
            {
  Name = "txtSoyad",
    Location = new Point(120, 57),
              Size = new Size(150, 20)
      };

  var lblTelefon = new Label { Text = "Telefon:", Location = new Point(20, 90), AutoSize = true };
 var txtTelefon = new TextBox
            {
   Name = "txtTelefon",
    Location = new Point(120, 87),
  Size = new Size(150, 20)
            };

   var lblEmail = new Label { Text = "E-mail:", Location = new Point(20, 120), AutoSize = true };
        var txtEmail = new TextBox
        {
            Name = "txtEmail",
         Location = new Point(120, 117),
    Size = new Size(150, 20)
            };

var lblAdres = new Label { Text = "Adres:", Location = new Point(20, 150), AutoSize = true };
       var txtAdres = new TextBox
     {
       Name = "txtAdres",
  Location = new Point(120, 147),
    Size = new Size(150, 60),
  Multiline = true
     };

            var lblSehir = new Label { Text = "Þehir:", Location = new Point(20, 220), AutoSize = true };
     var txtSehir = new TextBox
        {
  Name = "txtSehir",
     Location = new Point(120, 217),
              Size = new Size(150, 20)
            };

            // Butonlar
     var btnEkle = new Button
          {
     Text = "Ekle",
  Location = new Point(20, 300),
      Size = new Size(80, 30)
     };
   btnEkle.Click += BtnEkle_Click;

   var btnGuncelle = new Button
   {
      Text = "Güncelle",
       Location = new Point(110, 300),
       Size = new Size(80, 30)
   };
            btnGuncelle.Click += BtnGuncelle_Click;

            var btnSil = new Button
 {
    Text = "Sil",
  Location = new Point(200, 300),
     Size = new Size(80, 30)
  };
            btnSil.Click += BtnSil_Click;

            // DataGridView
     dgvMusteriler = new DataGridView
            {
                Location = new Point(340, 20),
     Size = new Size(620, 500),
       AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
       SelectionMode = DataGridViewSelectionMode.FullRowSelect,
     MultiSelect = false
            };
            dgvMusteriler.SelectionChanged += DgvMusteriler_SelectionChanged;

 // Kontrolleri gruba ekle
        grpMusteri.Controls.AddRange(new Control[]
    {
                lblAd, txtAd,
         lblSoyad, txtSoyad,
      lblTelefon, txtTelefon,
     lblEmail, txtEmail,
  lblAdres, txtAdres,
 lblSehir, txtSehir,
     btnEkle, btnGuncelle, btnSil
            });

            // Kontrolleri forma ekle
            this.Controls.AddRange(new Control[] { grpMusteri, dgvMusteriler });

 // Müþterileri yükle
     LoadMusteriler();
        }

        private void LoadMusteriler()
        {
   try
            {
                var musteriler = db.Musteriler.ToList();
  dgvMusteriler.DataSource = musteriler;
    }
      catch (Exception ex)
       {
  MessageBox.Show($"Müþteri listesi yüklenirken hata oluþtu: {ex.Message}", "Hata", 
  MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnEkle_Click(object sender, EventArgs e)
        {
   try
            {
 var txtAd = Controls.Find("txtAd", true)[0] as TextBox;
                var txtSoyad = Controls.Find("txtSoyad", true)[0] as TextBox;
             var txtTelefon = Controls.Find("txtTelefon", true)[0] as TextBox;
          var txtEmail = Controls.Find("txtEmail", true)[0] as TextBox;
           var txtAdres = Controls.Find("txtAdres", true)[0] as TextBox;
     var txtSehir = Controls.Find("txtSehir", true)[0] as TextBox;

                if (string.IsNullOrWhiteSpace(txtAd?.Text) ||
        string.IsNullOrWhiteSpace(txtSoyad?.Text) ||
        string.IsNullOrWhiteSpace(txtTelefon?.Text))
      {
         MessageBox.Show("Lütfen gerekli alanlarý doldurun!", "Uyarý",
     MessageBoxButtons.OK, MessageBoxIcon.Warning);
  return;
            }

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
                db.SaveChanges();
   LoadMusteriler();
       MessageBox.Show("Müþteri baþarýyla eklendi.");
      }
     catch (Exception ex)
    {
                MessageBox.Show($"Müþteri eklenirken hata oluþtu: {ex.Message}", "Hata",
        MessageBoxButtons.OK, MessageBoxIcon.Error);
     }
        }

        private void BtnGuncelle_Click(object sender, EventArgs e)
        {
            try
  {
       if (dgvMusteriler.SelectedRows.Count == 0) return;

                var musteriId = (int)dgvMusteriler.SelectedRows[0].Cells["MusteriID"].Value;
    var musteri = db.Musteriler.Find(musteriId);

      if (musteri != null)
       {
  var txtAd = Controls.Find("txtAd", true)[0] as TextBox;
       var txtSoyad = Controls.Find("txtSoyad", true)[0] as TextBox;
   var txtTelefon = Controls.Find("txtTelefon", true)[0] as TextBox;
 var txtEmail = Controls.Find("txtEmail", true)[0] as TextBox;
 var txtAdres = Controls.Find("txtAdres", true)[0] as TextBox;
         var txtSehir = Controls.Find("txtSehir", true)[0] as TextBox;

   musteri.Ad = txtAd.Text;
     musteri.Soyad = txtSoyad.Text;
                musteri.Telefon = txtTelefon.Text;
           musteri.Email = txtEmail.Text;
      musteri.Adres = txtAdres.Text;
      musteri.Sehir = txtSehir.Text;

        db.SaveChanges();
        LoadMusteriler();
          MessageBox.Show("Müþteri baþarýyla güncellendi.");
}
            }
     catch (Exception ex)
      {
                MessageBox.Show($"Müþteri güncellenirken hata oluþtu: {ex.Message}", "Hata",
     MessageBoxButtons.OK, MessageBoxIcon.Error);
   }
        }

        private void BtnSil_Click(object sender, EventArgs e)
        {
      try
    {
        if (dgvMusteriler.SelectedRows.Count == 0) return;

  if (MessageBox.Show("Seçili müþteriyi silmek istediðinize emin misiniz?", "Onay",
             MessageBoxButtons.YesNo) == DialogResult.Yes)
          {
               var musteriId = (int)dgvMusteriler.SelectedRows[0].Cells["MusteriID"].Value;
var musteri = db.Musteriler.Find(musteriId);

      if (musteri != null)
           {
             db.Musteriler.Remove(musteri);
              db.SaveChanges();
       LoadMusteriler();
      MessageBox.Show("Müþteri baþarýyla silindi.");
   }
             }
 }
         catch (Exception ex)
 {
         MessageBox.Show($"Müþteri silinirken hata oluþtu: {ex.Message}", "Hata",
      MessageBoxButtons.OK, MessageBoxIcon.Error);
}
      }

        private void DgvMusteriler_SelectionChanged(object sender, EventArgs e)
   {
   if (dgvMusteriler.SelectedRows.Count > 0)
            {
 var musteri = dgvMusteriler.SelectedRows[0].DataBoundItem as Musteri;
     if (musteri != null)
    {
        var txtAd = Controls.Find("txtAd", true)[0] as TextBox;
               var txtSoyad = Controls.Find("txtSoyad", true)[0] as TextBox;
     var txtTelefon = Controls.Find("txtTelefon", true)[0] as TextBox;
               var txtEmail = Controls.Find("txtEmail", true)[0] as TextBox;
     var txtAdres = Controls.Find("txtAdres", true)[0] as TextBox;
           var txtSehir = Controls.Find("txtSehir", true)[0] as TextBox;

            txtAd.Text = musteri.Ad;
        txtSoyad.Text = musteri.Soyad;
     txtTelefon.Text = musteri.Telefon;
     txtEmail.Text = musteri.Email;
            txtAdres.Text = musteri.Adres;
      txtSehir.Text = musteri.Sehir;
        }
      }
        }
    }
}