using System;
using System.Windows.Forms;
using System.Linq;
using WinFormsApp1.Models;
using System.Drawing;

namespace WinFormsApp1
{
    public class YedekParcaForm : Form
    {
        private TeknikServisContext db = new TeknikServisContext();
     private DataGridView dgvParcalar;

        public YedekParcaForm()
 {
InitializeYedekParcaForm();
}

  private void InitializeYedekParcaForm()
     {
            this.Text = "Yedek Parça Yönetimi";
  this.Size = new System.Drawing.Size(900, 600);
            this.StartPosition = FormStartPosition.CenterScreen;

            // Yedek parça bilgi giriþi için kontroller
       var grpParca = new GroupBox
            {
 Text = "Yedek Parça Bilgileri",
   Location = new System.Drawing.Point(20, 20),
         Size = new System.Drawing.Size(300, 400)
            };

            var lblParcaAdi = new Label { Text = "Parça Adý:", Location = new System.Drawing.Point(20, 30), AutoSize = true };
        var txtParcaAdi = new TextBox
 {
           Name = "txtParcaAdi",
           Location = new System.Drawing.Point(120, 27),
 Size = new System.Drawing.Size(150, 20)
            };

          var lblStokKodu = new Label { Text = "Stok Kodu:", Location = new System.Drawing.Point(20, 60), AutoSize = true };
         var txtStokKodu = new TextBox
            {
       Name = "txtStokKodu",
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

            var lblStokMiktari = new Label { Text = "Stok Miktarý:", Location = new System.Drawing.Point(20, 120), AutoSize = true };
        var txtStokMiktari = new TextBox
            {
       Name = "txtStokMiktari",
          Location = new System.Drawing.Point(120, 117),
   Size = new System.Drawing.Size(150, 20)
            };

            var lblBirimFiyat = new Label { Text = "Birim Fiyat:", Location = new System.Drawing.Point(20, 150), AutoSize = true };
            var txtBirimFiyat = new TextBox
         {
      Name = "txtBirimFiyat",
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
            dgvParcalar = new DataGridView
            {
     Location = new System.Drawing.Point(340, 20),
    Size = new System.Drawing.Size(520, 500),
       AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
     SelectionMode = DataGridViewSelectionMode.FullRowSelect,
      MultiSelect = false
 };
   dgvParcalar.SelectionChanged += DgvParcalar_SelectionChanged;

      // Kontrolleri gruba ekle
         grpParca.Controls.AddRange(new Control[]
            {
             lblParcaAdi, txtParcaAdi,
              lblStokKodu, txtStokKodu,
       lblMarka, txtMarka,
    lblStokMiktari, txtStokMiktari,
    lblBirimFiyat, txtBirimFiyat,
             btnEkle, btnGuncelle, btnSil
            });

            // Kontrolleri forma ekle
       this.Controls.AddRange(new Control[] { grpParca, dgvParcalar });

// Parçalarý yükle
            LoadParcalar();
        }

  private void LoadParcalar()
        {
    var parcalar = db.YedekParcalar.ToList();
    dgvParcalar.DataSource = parcalar;
        }

        private void BtnEkle_Click(object sender, EventArgs e)
     {
            var txtParcaAdi = Controls.Find("txtParcaAdi", true)[0] as TextBox;
  var txtStokKodu = Controls.Find("txtStokKodu", true)[0] as TextBox;
            var txtMarka = Controls.Find("txtMarka", true)[0] as TextBox;
            var txtStokMiktari = Controls.Find("txtStokMiktari", true)[0] as TextBox;
            var txtBirimFiyat = Controls.Find("txtBirimFiyat", true)[0] as TextBox;

            if (!int.TryParse(txtStokMiktari.Text, out int stokMiktari) ||
  !decimal.TryParse(txtBirimFiyat.Text, out decimal birimFiyat))
          {
      MessageBox.Show("Lütfen geçerli sayýsal deðerler girin!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
         return;
   }

       var yedekParca = new YedekParca
        {
        ParcaAdi = txtParcaAdi.Text,
         StokKodu = txtStokKodu.Text,
          Marka = txtMarka.Text,
      StokMiktari = stokMiktari,
    BirimFiyat = birimFiyat
     };

       db.YedekParcalar.Add(yedekParca);
    db.SaveChanges();
            LoadParcalar();
        MessageBox.Show("Yedek parça baþarýyla eklendi.");
        }

 private void BtnGuncelle_Click(object sender, EventArgs e)
        {
   if (dgvParcalar.SelectedRows.Count == 0) return;

            var parcaId = (int)dgvParcalar.SelectedRows[0].Cells["ParcaID"].Value;
        var parca = db.YedekParcalar.Find(parcaId);

     if (parca != null)
   {
   var txtParcaAdi = Controls.Find("txtParcaAdi", true)[0] as TextBox;
    var txtStokKodu = Controls.Find("txtStokKodu", true)[0] as TextBox;
    var txtMarka = Controls.Find("txtMarka", true)[0] as TextBox;
    var txtStokMiktari = Controls.Find("txtStokMiktari", true)[0] as TextBox;
   var txtBirimFiyat = Controls.Find("txtBirimFiyat", true)[0] as TextBox;

            if (!int.TryParse(txtStokMiktari.Text, out int stokMiktari) ||
     !decimal.TryParse(txtBirimFiyat.Text, out decimal birimFiyat))
        {
         MessageBox.Show("Lütfen geçerli sayýsal deðerler girin!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
       }

              parca.ParcaAdi = txtParcaAdi.Text;
                parca.StokKodu = txtStokKodu.Text;
  parca.Marka = txtMarka.Text;
       parca.StokMiktari = stokMiktari;
  parca.BirimFiyat = birimFiyat;

         db.SaveChanges();
      LoadParcalar();
 MessageBox.Show("Yedek parça baþarýyla güncellendi.");
            }
        }

        private void BtnSil_Click(object sender, EventArgs e)
      {
 if (dgvParcalar.SelectedRows.Count == 0) return;

  if (MessageBox.Show("Seçili yedek parçayý silmek istediðinize emin misiniz?", "Onay",
 MessageBoxButtons.YesNo) == DialogResult.Yes)
       {
             var parcaId = (int)dgvParcalar.SelectedRows[0].Cells["ParcaID"].Value;
          var parca = db.YedekParcalar.Find(parcaId);

     if (parca != null)
        {
           db.YedekParcalar.Remove(parca);
         db.SaveChanges();
            LoadParcalar();
      MessageBox.Show("Yedek parça baþarýyla silindi.");
    }
            }
        }

        private void DgvParcalar_SelectionChanged(object sender, EventArgs e)
   {
            if (dgvParcalar.SelectedRows.Count > 0)
  {
    var parca = dgvParcalar.SelectedRows[0].DataBoundItem as YedekParca;
                if (parca != null)
          {
        var txtParcaAdi = Controls.Find("txtParcaAdi", true)[0] as TextBox;
  var txtStokKodu = Controls.Find("txtStokKodu", true)[0] as TextBox;
          var txtMarka = Controls.Find("txtMarka", true)[0] as TextBox;
            var txtStokMiktari = Controls.Find("txtStokMiktari", true)[0] as TextBox;
      var txtBirimFiyat = Controls.Find("txtBirimFiyat", true)[0] as TextBox;

          txtParcaAdi.Text = parca.ParcaAdi;
       txtStokKodu.Text = parca.StokKodu;
      txtMarka.Text = parca.Marka;
     txtStokMiktari.Text = parca.StokMiktari.ToString();
 txtBirimFiyat.Text = parca.BirimFiyat.ToString();
                }
      }
        }
    }
}