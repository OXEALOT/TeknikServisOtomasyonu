using System;
using System.Windows.Forms;
using System.Drawing;
using System.Linq;
using WinFormsApp1.Models;

namespace WinFormsApp1
{
    public class LoginForm : Form
    {
        private TeknikServisContext db = new TeknikServisContext();
        private TextBox txtKullaniciAdi;
        private TextBox txtSifre;

public LoginForm()
        {
 InitializeLoginForm();
        }

        private void InitializeLoginForm()
        {
       this.Text = "Teknik Servis Otomasyonu - Giriş";
            this.Size = new Size(400, 500);
            this.StartPosition = FormStartPosition.CenterScreen;
   this.FormBorderStyle = FormBorderStyle.FixedDialog;
     this.MaximizeBox = false;
       this.MinimizeBox = false;
        this.BackColor = Color.White;

  // Logo/İkon
         var picLogo = new PictureBox
            {
       Size = new Size(100, 100),
  Location = new Point(150, 40),
        BackColor = Color.FromArgb(52, 73, 94),
       Image = null // Logo eklenebilir
            };
picLogo.SizeMode = PictureBoxSizeMode.StretchImage;

            // Başlık
            var lblTitle = new Label
 {
           Text = "Teknik Servis\nOtomasyonu",
    Font = new Font("Segoe UI", 18, FontStyle.Bold),
         ForeColor = Color.FromArgb(52, 73, 94),
        TextAlign = ContentAlignment.MiddleCenter,
      Size = new Size(300, 80),
      Location = new Point(50, 150)
            };

  // Kullanıcı adı
        var lblKullaniciAdi = new Label
    {
            Text = "Kullanıcı Adı",
 Font = new Font("Segoe UI", 10),
      ForeColor = Color.FromArgb(52, 73, 94),
         Location = new Point(50, 240),
    AutoSize = true
          };

            txtKullaniciAdi = new TextBox
            {
      Location = new Point(50, 265),
        Size = new Size(300, 30),
         Font = new Font("Segoe UI", 12),
       BorderStyle = BorderStyle.FixedSingle
        };

          // Şifre
          var lblSifre = new Label
     {
    Text = "Şifre",
          Font = new Font("Segoe UI", 10),
       ForeColor = Color.FromArgb(52, 73, 94),
           Location = new Point(50, 305),
      AutoSize = true
    };

            txtSifre = new TextBox
            {
            Location = new Point(50, 330),
        Size = new Size(300, 30),
       Font = new Font("Segoe UI", 12),
 BorderStyle = BorderStyle.FixedSingle,
                PasswordChar = '●'
            };

         // Giriş butonu
         var btnGiris = new Button
            {
          Text = "Giriş Yap",
   Size = new Size(300, 45),
                Location = new Point(50, 380),
          FlatStyle = FlatStyle.Flat,
  BackColor = Color.FromArgb(52, 73, 94),
              ForeColor = Color.White,
        Font = new Font("Segoe UI", 12)
       };
   btnGiris.FlatAppearance.BorderSize = 0;
            btnGiris.Click += BtnGiris_Click;

     // Kontrolleri forma ekle
this.Controls.AddRange(new Control[]
            {
     picLogo,
                lblTitle,
   lblKullaniciAdi,
     txtKullaniciAdi,
        lblSifre,
      txtSifre,
            btnGiris
            });

            // Enter tuşu ile giriş
   this.AcceptButton = btnGiris;
    }

        private void BtnGiris_Click(object sender, EventArgs e)
        {
       if (string.IsNullOrWhiteSpace(txtKullaniciAdi.Text) || string.IsNullOrWhiteSpace(txtSifre.Text))
            {
       MessageBox.Show("Lütfen kullanıcı adı ve şifre giriniz.", "Uyarı",
       MessageBoxButtons.OK, MessageBoxIcon.Warning);
        return;
            }

    try
        {
        var personel = db.Personel.FirstOrDefault(p =>
   p.KullaniciAdi == txtKullaniciAdi.Text &&
       p.Sifre == txtSifre.Text &&
              p.AktifMi);

                if (personel != null)
     {
             this.Hide();
       var mainForm = new Form1();
  mainForm.FormClosed += (s, args) => this.Close();
        mainForm.Show();
                }
 else
       {
    MessageBox.Show("Kullanıcı adı veya şifre hatalı!", "Hata",
     MessageBoxButtons.OK, MessageBoxIcon.Error);
 }
            }
          catch (Exception ex)
  {
     MessageBox.Show($"Giriş yapılırken bir hata oluştu: {ex.Message}", "Hata",
             MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}