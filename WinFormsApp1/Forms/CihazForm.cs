using System;
using System.Windows.Forms;
using System.Linq;
using WinFormsApp1.Models;
using Microsoft.EntityFrameworkCore;
using System.Drawing;

namespace WinFormsApp1
{
    public class CihazForm : Form
    {
  private TeknikServisContext db = new TeknikServisContext();
        private DataGridView dgvCihazlar;

      public CihazForm()
        {
            InitializeCihazForm();
        }

        private void InitializeCihazForm()
        {
         this.Text = "Cihaz Ýþlemleri";
   this.Size = new System.Drawing.Size(1000, 600);
   this.StartPosition = FormStartPosition.CenterScreen;

   // Cihaz bilgi giriþi için kontroller
            var grpCihaz = new GroupBox
     {
      Text = "Cihaz Bilgileri",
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

  var lblCihazTipi = new Label { Text = "Cihaz Tipi:", Location = new System.Drawing.Point(20, 60), AutoSize = true };
       var txtCihazTipi = new TextBox
        {
     Name = "txtCihazTipi",
            Location = new System.Drawing.Point(120, 57),
    Size = new System.Drawing.Size(150, 20)
            };

            var lblMarka = new Label { Text = "Marka:", Location = new System.Drawing.Point(20, 90), AutoSize = true };
       var txtMarka = new TextBox
        {
 Name = "txtMarka",
         Location = new System.Drawing.Point(120, 87),
                Size = new System.Drawing.Size(150, 20)
 };

        var lblModel = new Label { Text = "Model:", Location = new System.Drawing.Point(20, 120), AutoSize = true };
            var txtModel = new TextBox
            {
         Name = "txtModel",
     Location = new System.Drawing.Point(120, 117),
       Size = new System.Drawing.Size(150, 20)
         };

            var lblSeriNo = new Label { Text = "Seri No:", Location = new System.Drawing.Point(20, 150), AutoSize = true };
         var txtSeriNo = new TextBox
            {
              Name = "txtSeriNo",
     Location = new System.Drawing.Point(120, 147),
Size = new System.Drawing.Size(150, 20)
            };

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
            dgvCihazlar = new DataGridView
     {
           Location = new System.Drawing.Point(340, 20),
       Size = new System.Drawing.Size(620, 500),
     AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
      SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            MultiSelect = false
 };
  dgvCihazlar.SelectionChanged += DgvCihazlar_SelectionChanged;

      // Kontrolleri gruba ekle
      grpCihaz.Controls.AddRange(new Control[]
            {
        lblMusteri, cmbMusteri,
      lblCihazTipi, txtCihazTipi,
                lblMarka, txtMarka,
         lblModel, txtModel,
          lblSeriNo, txtSeriNo,
      btnEkle, btnGuncelle, btnSil
   });

   // Kontrolleri forma ekle
    this.Controls.AddRange(new Control[] { grpCihaz, dgvCihazlar });

       // Müþteri ComboBox'ýný doldur
      LoadMusteriler();
   // Cihazlarý yükle
            LoadCihazlar();
        }

        private void LoadMusteriler()
        {
 var cmbMusteri = Controls.Find("cmbMusteri", true)[0] as ComboBox;
            var musteriler = db.Musteriler.ToList();
       cmbMusteri.DataSource = musteriler;
  cmbMusteri.DisplayMember = "Ad";
      cmbMusteri.ValueMember = "MusteriID";
        }

        private void LoadCihazlar()
        {
 var cihazlar = db.Cihazlar
     .Include(c => c.Musteri)
   .Select(c => new
      {
         c.CihazID,
             MusteriAdi = c.Musteri.Ad + " " + c.Musteri.Soyad,
c.CihazTipi,
      c.Marka,
  c.Model,
  c.SeriNo,
        c.KayitTarihi
       })
    .ToList();

     dgvCihazlar.DataSource = cihazlar;
     }

        private void BtnEkle_Click(object sender, EventArgs e)
        {
      var cmbMusteri = Controls.Find("cmbMusteri", true)[0] as ComboBox;
 var txtCihazTipi = Controls.Find("txtCihazTipi", true)[0] as TextBox;
       var txtMarka = Controls.Find("txtMarka", true)[0] as TextBox;
        var txtModel = Controls.Find("txtModel", true)[0] as TextBox;
            var txtSeriNo = Controls.Find("txtSeriNo", true)[0] as TextBox;

       if (string.IsNullOrWhiteSpace(txtCihazTipi.Text) ||
           string.IsNullOrWhiteSpace(txtMarka.Text) ||
   string.IsNullOrWhiteSpace(txtModel.Text))
            {
          MessageBox.Show("Lütfen gerekli alanlarý doldurun!", "Uyarý", MessageBoxButtons.OK, MessageBoxIcon.Warning);
      return;
   }

 var cihaz = new Cihaz
            {
   MusteriID = (int)cmbMusteri.SelectedValue,
     CihazTipi = txtCihazTipi.Text,
      Marka = txtMarka.Text,
             Model = txtModel.Text,
            SeriNo = txtSeriNo.Text,
                KayitTarihi = DateTime.Now
   };

     db.Cihazlar.Add(cihaz);
            db.SaveChanges();
      LoadCihazlar();
      MessageBox.Show("Cihaz baþarýyla eklendi.");
        }

        private void BtnGuncelle_Click(object sender, EventArgs e)
        {
            if (dgvCihazlar.SelectedRows.Count == 0) return;

         var cihazId = (int)dgvCihazlar.SelectedRows[0].Cells["CihazID"].Value;
   var cihaz = db.Cihazlar.Find(cihazId);

 if (cihaz != null)
            {
     var cmbMusteri = Controls.Find("cmbMusteri", true)[0] as ComboBox;
                var txtCihazTipi = Controls.Find("txtCihazTipi", true)[0] as TextBox;
        var txtMarka = Controls.Find("txtMarka", true)[0] as TextBox;
 var txtModel = Controls.Find("txtModel", true)[0] as TextBox;
          var txtSeriNo = Controls.Find("txtSeriNo", true)[0] as TextBox;

        cihaz.MusteriID = (int)cmbMusteri.SelectedValue;
  cihaz.CihazTipi = txtCihazTipi.Text;
                cihaz.Marka = txtMarka.Text;
     cihaz.Model = txtModel.Text;
   cihaz.SeriNo = txtSeriNo.Text;

             db.SaveChanges();
                LoadCihazlar();
    MessageBox.Show("Cihaz baþarýyla güncellendi.");
  }
        }

        private void BtnSil_Click(object sender, EventArgs e)
        {
   if (dgvCihazlar.SelectedRows.Count == 0) return;

            if (MessageBox.Show("Seçili cihazý silmek istediðinize emin misiniz?", "Onay",
     MessageBoxButtons.YesNo) == DialogResult.Yes)
 {
           var cihazId = (int)dgvCihazlar.SelectedRows[0].Cells["CihazID"].Value;
  var cihaz = db.Cihazlar.Find(cihazId);

       if (cihaz != null)
    {
db.Cihazlar.Remove(cihaz);
     db.SaveChanges();
        LoadCihazlar();
     MessageBox.Show("Cihaz baþarýyla silindi.");
          }
            }
        }

        private void DgvCihazlar_SelectionChanged(object sender, EventArgs e)
        {
      if (dgvCihazlar.SelectedRows.Count > 0)
    {
    var cihazId = (int)dgvCihazlar.SelectedRows[0].Cells["CihazID"].Value;
            var cihaz = db.Cihazlar.Find(cihazId);

           if (cihaz != null)
  {
     var cmbMusteri = Controls.Find("cmbMusteri", true)[0] as ComboBox;
     var txtCihazTipi = Controls.Find("txtCihazTipi", true)[0] as TextBox;
           var txtMarka = Controls.Find("txtMarka", true)[0] as TextBox;
            var txtModel = Controls.Find("txtModel", true)[0] as TextBox;
             var txtSeriNo = Controls.Find("txtSeriNo", true)[0] as TextBox;

       cmbMusteri.SelectedValue = cihaz.MusteriID;
          txtCihazTipi.Text = cihaz.CihazTipi;
        txtMarka.Text = cihaz.Marka;
         txtModel.Text = cihaz.Model;
       txtSeriNo.Text = cihaz.SeriNo;
      }
            }
 }
    }
}