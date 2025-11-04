using System;
using System.Windows.Forms;
using System.Linq;
using WinFormsApp1.Models;
using Microsoft.EntityFrameworkCore;
using System.Drawing;

namespace WinFormsApp1
{
    public class RandevuForm : Form
    {
        private TeknikServisContext db = new TeknikServisContext();
   private DataGridView dgvRandevular;

   public RandevuForm()
        {
     InitializeRandevuForm();
        }

      private void InitializeRandevuForm()
        {
        this.Text = "Randevu Ýþlemleri";
            this.Size = new System.Drawing.Size(1000, 600);
  this.StartPosition = FormStartPosition.CenterScreen;

          // Randevu bilgi giriþi için kontroller
var grpRandevu = new GroupBox
          {
 Text = "Randevu Bilgileri",
 Location = new System.Drawing.Point(20, 20),
      Size = new System.Drawing.Size(300, 500)
    };

       var lblMusteri = new Label { Text = "Müþteri:", Location = new System.Drawing.Point(20, 30), AutoSize = true };
        var cmbMusteri = new ComboBox
        {
      Name = "cmbMusteri",
                Location = new System.Drawing.Point(120, 27),
                Size = new System.Drawing.Size(150, 20),
      DropDownStyle = ComboBoxStyle.DropDownList
            };

            var lblTarih = new Label { Text = "Tarih:", Location = new System.Drawing.Point(20, 60), AutoSize = true };
          var dtpTarih = new DateTimePicker
 {
   Name = "dtpTarih",
              Location = new System.Drawing.Point(120, 57),
     Size = new System.Drawing.Size(150, 20),
  Format = DateTimePickerFormat.Custom,
                CustomFormat = "dd.MM.yyyy HH:mm"
            };

    var lblArizaBilgisi = new Label { Text = "Arýza Bilgisi:", Location = new System.Drawing.Point(20, 90), AutoSize = true };
            var txtArizaBilgisi = new TextBox
          {
                Name = "txtArizaBilgisi",
      Location = new System.Drawing.Point(120, 87),
 Size = new System.Drawing.Size(150, 60),
    Multiline = true
         };

 var lblDurum = new Label { Text = "Durum:", Location = new System.Drawing.Point(20, 160), AutoSize = true };
            var cmbDurum = new ComboBox
            {
      Name = "cmbDurum",
         Location = new System.Drawing.Point(120, 157),
          Size = new System.Drawing.Size(150, 20),
        DropDownStyle = ComboBoxStyle.DropDownList
};
            cmbDurum.Items.AddRange(new object[] { "Beklemede", "Onaylandý", "Ýptal", "Tamamlandý" });

            // Butonlar
            var btnEkle = new Button
{
     Text = "Ekle",
         Location = new System.Drawing.Point(20, 200),
      Size = new System.Drawing.Size(80, 30)
            };
          btnEkle.Click += BtnEkle_Click;

        var btnGuncelle = new Button
   {
      Text = "Güncelle",
    Location = new System.Drawing.Point(110, 200),
     Size = new System.Drawing.Size(80, 30)
            };
            btnGuncelle.Click += BtnGuncelle_Click;

      var btnSil = new Button
       {
 Text = "Sil",
     Location = new System.Drawing.Point(200, 200),
          Size = new System.Drawing.Size(80, 30)
          };
            btnSil.Click += BtnSil_Click;

       // DataGridView
    dgvRandevular = new DataGridView
    {
    Location = new System.Drawing.Point(340, 20),
   Size = new System.Drawing.Size(620, 500),
       AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
   SelectionMode = DataGridViewSelectionMode.FullRowSelect,
  MultiSelect = false
   };
            dgvRandevular.SelectionChanged += DgvRandevular_SelectionChanged;

            // Kontrolleri gruba ekle
            grpRandevu.Controls.AddRange(new Control[]
            {
         lblMusteri, cmbMusteri,
lblTarih, dtpTarih,
     lblArizaBilgisi, txtArizaBilgisi,
                lblDurum, cmbDurum,
                btnEkle, btnGuncelle, btnSil
       });

     // Kontrolleri forma ekle
    this.Controls.AddRange(new Control[] { grpRandevu, dgvRandevular });

            // Müþteri ComboBox'ýný doldur
            LoadMusteriler();
         // Randevularý yükle
     LoadRandevular();
        }

        private void LoadMusteriler()
        {
       var cmbMusteri = Controls.Find("cmbMusteri", true)[0] as ComboBox;
      var musteriler = db.Musteriler
    .Select(m => new { m.MusteriID, AdSoyad = m.Ad + " " + m.Soyad })
     .ToList();
       cmbMusteri.DataSource = musteriler;
            cmbMusteri.DisplayMember = "AdSoyad";
            cmbMusteri.ValueMember = "MusteriID";
        }

        private void LoadRandevular()
      {
            var randevular = db.Randevular
        .Include(r => r.Musteri)
    .Select(r => new
 {
     r.RandevuID,
            MusteriAdi = r.Musteri.Ad + " " + r.Musteri.Soyad,
     r.RandevuTarihi,
          r.ArizaBilgisi,
              r.Durum,
   r.OlusturmaTarihi
      })
       .OrderByDescending(r => r.RandevuTarihi)
    .ToList();

      dgvRandevular.DataSource = randevular;
}

 private void BtnEkle_Click(object sender, EventArgs e)
   {
            var cmbMusteri = Controls.Find("cmbMusteri", true)[0] as ComboBox;
        var dtpTarih = Controls.Find("dtpTarih", true)[0] as DateTimePicker;
var txtArizaBilgisi = Controls.Find("txtArizaBilgisi", true)[0] as TextBox;
  var cmbDurum = Controls.Find("cmbDurum", true)[0] as ComboBox;

            if (cmbMusteri.SelectedValue == null || string.IsNullOrWhiteSpace(txtArizaBilgisi.Text))
        {
        MessageBox.Show("Lütfen gerekli alanlarý doldurun!", "Uyarý", MessageBoxButtons.OK, MessageBoxIcon.Warning);
       return;
      }

    var randevu = new Randevu
            {
  MusteriID = (int)cmbMusteri.SelectedValue,
      RandevuTarihi = dtpTarih.Value,
                ArizaBilgisi = txtArizaBilgisi.Text,
         Durum = cmbDurum.Text,
       OlusturmaTarihi = DateTime.Now
  };

         db.Randevular.Add(randevu);
            db.SaveChanges();
    LoadRandevular();
            MessageBox.Show("Randevu baþarýyla eklendi.");
    }

        private void BtnGuncelle_Click(object sender, EventArgs e)
   {
      if (dgvRandevular.SelectedRows.Count == 0) return;

   var randevuId = (int)dgvRandevular.SelectedRows[0].Cells["RandevuID"].Value;
            var randevu = db.Randevular.Find(randevuId);

            if (randevu != null)
     {
      var cmbMusteri = Controls.Find("cmbMusteri", true)[0] as ComboBox;
     var dtpTarih = Controls.Find("dtpTarih", true)[0] as DateTimePicker;
     var txtArizaBilgisi = Controls.Find("txtArizaBilgisi", true)[0] as TextBox;
        var cmbDurum = Controls.Find("cmbDurum", true)[0] as ComboBox;

       randevu.MusteriID = (int)cmbMusteri.SelectedValue;
       randevu.RandevuTarihi = dtpTarih.Value;
      randevu.ArizaBilgisi = txtArizaBilgisi.Text;
             randevu.Durum = cmbDurum.Text;

                db.SaveChanges();
          LoadRandevular();
     MessageBox.Show("Randevu baþarýyla güncellendi.");
            }
    }

        private void BtnSil_Click(object sender, EventArgs e)
   {
            if (dgvRandevular.SelectedRows.Count == 0) return;

            if (MessageBox.Show("Seçili randevuyu silmek istediðinize emin misiniz?", "Onay",
        MessageBoxButtons.YesNo) == DialogResult.Yes)
       {
       var randevuId = (int)dgvRandevular.SelectedRows[0].Cells["RandevuID"].Value;
  var randevu = db.Randevular.Find(randevuId);

                if (randevu != null)
        {
          db.Randevular.Remove(randevu);
            db.SaveChanges();
         LoadRandevular();
            MessageBox.Show("Randevu baþarýyla silindi.");
    }
            }
        }

        private void DgvRandevular_SelectionChanged(object sender, EventArgs e)
     {
 if (dgvRandevular.SelectedRows.Count > 0)
  {
                var randevuId = (int)dgvRandevular.SelectedRows[0].Cells["RandevuID"].Value;
        var randevu = db.Randevular.Find(randevuId);

          if (randevu != null)
      {
           var cmbMusteri = Controls.Find("cmbMusteri", true)[0] as ComboBox;
          var dtpTarih = Controls.Find("dtpTarih", true)[0] as DateTimePicker;
     var txtArizaBilgisi = Controls.Find("txtArizaBilgisi", true)[0] as TextBox;
             var cmbDurum = Controls.Find("cmbDurum", true)[0] as ComboBox;

      cmbMusteri.SelectedValue = randevu.MusteriID;
        dtpTarih.Value = randevu.RandevuTarihi;
       txtArizaBilgisi.Text = randevu.ArizaBilgisi;
         cmbDurum.Text = randevu.Durum;
                }
          }
        }
    }
}