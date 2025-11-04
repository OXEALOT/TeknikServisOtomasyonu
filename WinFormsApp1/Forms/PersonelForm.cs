using System;
using System.Windows.Forms;
using System.Linq;
using WinFormsApp1.Models;
using System.Drawing;

namespace WinFormsApp1
{
    public class PersonelForm : Form
    {
      private TeknikServisContext db = new TeknikServisContext();
        private DataGridView dgvPersonel;

  public PersonelForm()
        {
     InitializePersonelForm();
        }

        private void InitializePersonelForm()
        {
            this.Text = "Personel Yönetimi";
        this.Size = new System.Drawing.Size(1000, 600);
  this.StartPosition = FormStartPosition.CenterScreen;

        // Personel bilgi giriþi için kontroller
            var grpPersonel = new GroupBox
            {
      Text = "Personel Bilgileri",
    Location = new System.Drawing.Point(20, 20),
  Size = new System.Drawing.Size(300, 500)
        };

            var lblAd = new Label { Text = "Ad:", Location = new System.Drawing.Point(20, 30), AutoSize = true };
         var txtAd = new TextBox
   {
   Name = "txtAd",
         Location = new System.Drawing.Point(120, 27),
      Size = new System.Drawing.Size(150, 20)
       };

            var lblSoyad = new Label { Text = "Soyad:", Location = new System.Drawing.Point(20, 60), AutoSize = true };
            var txtSoyad = new TextBox
      {
    Name = "txtSoyad",
            Location = new System.Drawing.Point(120, 57),
            Size = new System.Drawing.Size(150, 20)
          };

   var lblTelefon = new Label { Text = "Telefon:", Location = new System.Drawing.Point(20, 90), AutoSize = true };
            var txtTelefon = new TextBox
  {
      Name = "txtTelefon",
           Location = new System.Drawing.Point(120, 87),
        Size = new System.Drawing.Size(150, 20)
         };

var lblEmail = new Label { Text = "Email:", Location = new System.Drawing.Point(20, 120), AutoSize = true };
            var txtEmail = new TextBox
            {
    Name = "txtEmail",
        Location = new System.Drawing.Point(120, 117),
   Size = new System.Drawing.Size(150, 20)
   };

   var lblPozisyon = new Label { Text = "Pozisyon:", Location = new System.Drawing.Point(20, 150), AutoSize = true };
            var txtPozisyon = new TextBox
        {
        Name = "txtPozisyon",
         Location = new System.Drawing.Point(120, 147),
  Size = new System.Drawing.Size(150, 20)
       };

       var lblKullaniciAdi = new Label { Text = "Kullanýcý Adý:", Location = new System.Drawing.Point(20, 180), AutoSize = true };
         var txtKullaniciAdi = new TextBox
  {
       Name = "txtKullaniciAdi",
  Location = new System.Drawing.Point(120, 177),
                Size = new System.Drawing.Size(150, 20)
            };

var lblSifre = new Label { Text = "Þifre:", Location = new System.Drawing.Point(20, 210), AutoSize = true };
            var txtSifre = new TextBox
            {
      Name = "txtSifre",
  Location = new System.Drawing.Point(120, 207),
        Size = new System.Drawing.Size(150, 20),
    PasswordChar = '*'
            };

            var chkAktif = new CheckBox
            {
 Name = "chkAktif",
       Text = "Aktif",
  Location = new System.Drawing.Point(120, 237),
          Checked = true
          };

            // Butonlar
      var btnEkle = new Button
            {
     Text = "Ekle",
   Location = new System.Drawing.Point(20, 280),
  Size = new System.Drawing.Size(80, 30)
  };
btnEkle.Click += BtnEkle_Click;

            var btnGuncelle = new Button
         {
         Text = "Güncelle",
     Location = new System.Drawing.Point(110, 280),
       Size = new System.Drawing.Size(80, 30)
            };
      btnGuncelle.Click += BtnGuncelle_Click;

  var btnSil = new Button
         {
      Text = "Sil",
                Location = new System.Drawing.Point(200, 280),
    Size = new System.Drawing.Size(80, 30)
        };
      btnSil.Click += BtnSil_Click;

            // DataGridView
        dgvPersonel = new DataGridView
      {
      Location = new System.Drawing.Point(340, 20),
             Size = new System.Drawing.Size(620, 500),
     AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
              MultiSelect = false
        };
       dgvPersonel.SelectionChanged += DgvPersonel_SelectionChanged;

        // Kontrolleri gruba ekle
  grpPersonel.Controls.AddRange(new Control[]
       {
        lblAd, txtAd,
         lblSoyad, txtSoyad,
      lblTelefon, txtTelefon,
    lblEmail, txtEmail,
                lblPozisyon, txtPozisyon,
        lblKullaniciAdi, txtKullaniciAdi,
          lblSifre, txtSifre,
     chkAktif,
         btnEkle, btnGuncelle, btnSil
});

     // Kontrolleri forma ekle
      this.Controls.AddRange(new Control[] { grpPersonel, dgvPersonel });

            // Personel listesini yükle
            LoadPersonel();
        }

        private void LoadPersonel()
  {
            var personel = db.Personel.Select(p => new
    {
         p.PersonelID,
     p.Ad,
                p.Soyad,
             p.Telefon,
     p.Email,
p.Pozisyon,
       p.KullaniciAdi,
           p.AktifMi,
         p.KayitTarihi
     }).ToList();

            dgvPersonel.DataSource = personel;
          if (dgvPersonel.Columns.Contains("Sifre"))
     dgvPersonel.Columns["Sifre"].Visible = false;
        }

   private void BtnEkle_Click(object sender, EventArgs e)
        {
            var txtAd = Controls.Find("txtAd", true)[0] as TextBox;
            var txtSoyad = Controls.Find("txtSoyad", true)[0] as TextBox;
      var txtTelefon = Controls.Find("txtTelefon", true)[0] as TextBox;
        var txtEmail = Controls.Find("txtEmail", true)[0] as TextBox;
            var txtPozisyon = Controls.Find("txtPozisyon", true)[0] as TextBox;
         var txtKullaniciAdi = Controls.Find("txtKullaniciAdi", true)[0] as TextBox;
      var txtSifre = Controls.Find("txtSifre", true)[0] as TextBox;
      var chkAktif = Controls.Find("chkAktif", true)[0] as CheckBox;

        if (string.IsNullOrWhiteSpace(txtAd.Text) ||
                string.IsNullOrWhiteSpace(txtSoyad.Text) ||
      string.IsNullOrWhiteSpace(txtKullaniciAdi.Text) ||
        string.IsNullOrWhiteSpace(txtSifre.Text))
   {
       MessageBox.Show("Lütfen gerekli alanlarý doldurun!", "Uyarý", MessageBoxButtons.OK, MessageBoxIcon.Warning);
         return;
            }

     var personel = new Personel
            {
       Ad = txtAd.Text,
       Soyad = txtSoyad.Text,
        Telefon = txtTelefon.Text,
             Email = txtEmail.Text,
        Pozisyon = txtPozisyon.Text,
  KullaniciAdi = txtKullaniciAdi.Text,
       Sifre = txtSifre.Text,
       AktifMi = chkAktif.Checked,
        KayitTarihi = DateTime.Now
  };

      db.Personel.Add(personel);
db.SaveChanges();
       LoadPersonel();
         MessageBox.Show("Personel baþarýyla eklendi.");
    }

        private void BtnGuncelle_Click(object sender, EventArgs e)
        {
     if (dgvPersonel.SelectedRows.Count == 0) return;

  var personelId = (int)dgvPersonel.SelectedRows[0].Cells["PersonelID"].Value;
    var personel = db.Personel.Find(personelId);

            if (personel != null)
            {
          var txtAd = Controls.Find("txtAd", true)[0] as TextBox;
    var txtSoyad = Controls.Find("txtSoyad", true)[0] as TextBox;
 var txtTelefon = Controls.Find("txtTelefon", true)[0] as TextBox;
       var txtEmail = Controls.Find("txtEmail", true)[0] as TextBox;
                var txtPozisyon = Controls.Find("txtPozisyon", true)[0] as TextBox;
        var txtKullaniciAdi = Controls.Find("txtKullaniciAdi", true)[0] as TextBox;
          var txtSifre = Controls.Find("txtSifre", true)[0] as TextBox;
   var chkAktif = Controls.Find("chkAktif", true)[0] as CheckBox;

              personel.Ad = txtAd.Text;
        personel.Soyad = txtSoyad.Text;
      personel.Telefon = txtTelefon.Text;
        personel.Email = txtEmail.Text;
    personel.Pozisyon = txtPozisyon.Text;
       personel.KullaniciAdi = txtKullaniciAdi.Text;
   if (!string.IsNullOrWhiteSpace(txtSifre.Text))
           personel.Sifre = txtSifre.Text;
    personel.AktifMi = chkAktif.Checked;

                db.SaveChanges();
     LoadPersonel();
                MessageBox.Show("Personel baþarýyla güncellendi.");
  }
        }

        private void BtnSil_Click(object sender, EventArgs e)
        {
    if (dgvPersonel.SelectedRows.Count == 0) return;

            if (MessageBox.Show("Seçili personeli silmek istediðinize emin misiniz?", "Onay",
         MessageBoxButtons.YesNo) == DialogResult.Yes)
     {
           var personelId = (int)dgvPersonel.SelectedRows[0].Cells["PersonelID"].Value;
       var personel = db.Personel.Find(personelId);

       if (personel != null)
    {
db.Personel.Remove(personel);
          db.SaveChanges();
         LoadPersonel();
  MessageBox.Show("Personel baþarýyla silindi.");
      }
            }
        }

      private void DgvPersonel_SelectionChanged(object sender, EventArgs e)
        {
         if (dgvPersonel.SelectedRows.Count > 0)
        {
       var personelId = (int)dgvPersonel.SelectedRows[0].Cells["PersonelID"].Value;
  var personel = db.Personel.Find(personelId);

        if (personel != null)
                {
            var txtAd = Controls.Find("txtAd", true)[0] as TextBox;
            var txtSoyad = Controls.Find("txtSoyad", true)[0] as TextBox;
        var txtTelefon = Controls.Find("txtTelefon", true)[0] as TextBox;
       var txtEmail = Controls.Find("txtEmail", true)[0] as TextBox;
           var txtPozisyon = Controls.Find("txtPozisyon", true)[0] as TextBox;
  var txtKullaniciAdi = Controls.Find("txtKullaniciAdi", true)[0] as TextBox;
     var chkAktif = Controls.Find("chkAktif", true)[0] as CheckBox;

    txtAd.Text = personel.Ad;
         txtSoyad.Text = personel.Soyad;
   txtTelefon.Text = personel.Telefon;
    txtEmail.Text = personel.Email;
              txtPozisyon.Text = personel.Pozisyon;
        txtKullaniciAdi.Text = personel.KullaniciAdi;
   chkAktif.Checked = personel.AktifMi;
             }
            }
        }
    }
}