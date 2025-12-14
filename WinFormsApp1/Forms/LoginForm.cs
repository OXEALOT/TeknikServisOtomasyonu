using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using WinFormsApp1.Models;
using WinFormsApp1.Helpers;
using Microsoft.EntityFrameworkCore;

namespace WinFormsApp1
{
    public class LoginForm : Form
    {
        private TextBox txtKullaniciAdi;
        private TextBox txtSifre;
        private Button btnGiris;
        private readonly TeknikServisContext db = new TeknikServisContext();
 public static Personel GirisYapanPersonel { get; private set; }

        public LoginForm()
        {
        InitializeLoginForm();
   }

 private void InitializeLoginForm()
        {
            this.Text = "Giriş Yap";
          this.Size = new Size(400, 500);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
       this.MaximizeBox = false;
this.MinimizeBox = false;
 this.BackColor = Color.White;

      // Logo/Başlık
     var lblBaslik = new Label
         {
     Text = "Teknik Servis Otomasyonu",
      Font = new Font("Segoe UI", 24, FontStyle.Bold),
                ForeColor = Color.FromArgb(52, 73, 94),
             TextAlign = ContentAlignment.MiddleCenter,
   Size = new Size(300, 100),
     Location = new Point(50, 40)
          };

       // Kullanıcı Adı
          var lblKullaniciAdi = new Label
      {
     Text = "Kullanıcı Adı",
     Font = new Font("Segoe UI", 10),
   Size = new Size(300, 20),
      Location = new Point(50, 160)
 };

      txtKullaniciAdi = new TextBox
            {
     Size = new Size(300, 30),
     Location = new Point(50, 185),
                Font = new Font("Segoe UI", 12),
  BorderStyle = BorderStyle.FixedSingle
};

            // Şifre
    var lblSifre = new Label
    {
    Text = "Şifre",
      Font = new Font("Segoe UI", 10),
     Size = new Size(300, 20),
 Location = new Point(50, 230)
     };

 txtSifre = new TextBox
            {
                Size = new Size(300, 30),
       Location = new Point(50, 255),
    Font = new Font("Segoe UI", 12),
      BorderStyle = BorderStyle.FixedSingle,
          PasswordChar = '●'
            };

          // Giriş Butonu
  btnGiris = new Button
     {
         Text = "Giriş Yap",
       Size = new Size(300, 45),
    Location = new Point(50, 320),
  FlatStyle = FlatStyle.Flat,
 BackColor = Color.FromArgb(52, 73, 94),
           ForeColor = Color.White,
         Font = new Font("Segoe UI", 12)
    };
       btnGiris.FlatAppearance.BorderSize = 0;
   btnGiris.Click += BtnGiris_Click;

    
 

         
     var lblVersion = new Label
         {
        Text = "Version 1.0",
Font = new Font("Segoe UI", 8),
   ForeColor = Color.Gray,
     TextAlign = ContentAlignment.MiddleCenter,
    Size = new Size(300, 20),
      Location = new Point(50, 400)
            };

            this.Controls.AddRange(new Control[]
     {
   lblBaslik,
      lblKullaniciAdi,
    txtKullaniciAdi,
        lblSifre,
            txtSifre,
    btnGiris,
      lblVersion
  });

       // Enter key handler
 this.AcceptButton = btnGiris;

            // Add hover effects
         btnGiris.MouseEnter += (s, e) => btnGiris.BackColor = Color.FromArgb(72, 93, 114);
            btnGiris.MouseLeave += (s, e) => btnGiris.BackColor = Color.FromArgb(52, 73, 94);

            // Input validation and real-time feedback
txtKullaniciAdi.TextChanged += ValidateInput;
          txtSifre.TextChanged += ValidateInput;
    }

      private void ValidateInput(object sender, EventArgs e)
        {
  btnGiris.Enabled = !string.IsNullOrWhiteSpace(txtKullaniciAdi.Text) && 
    !string.IsNullOrWhiteSpace(txtSifre.Text);
        }

        private void BtnGiris_Click(object sender, EventArgs e)
            {
                if (!DatabaseConnectionHelper.EnsureConnection(db, this))
                {
                    MessageBox.Show("Veritabanı bağlantısı kurulamadı. Lütfen bağlantınızı kontrol edin.", 
                        "Bağlantı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                try
                {
           btnGiris.Enabled = false;
              Cursor = Cursors.WaitCursor;

        var personel = db.Personel
        .FirstOrDefault(p => p.KullaniciAdi == txtKullaniciAdi.Text && 
       p.Sifre == txtSifre.Text && 
           p.AktifMi);

  if (personel != null)
      {
            GirisYapanPersonel = personel;
           this.DialogResult = DialogResult.OK;
   this.Close();
       }
      else
       {
     MessageBox.Show("Kullanıcı adı veya şifre hatalı!", "Hata", 
   MessageBoxButtons.OK, MessageBoxIcon.Error);
     txtSifre.Clear();
    txtSifre.Focus();
                }
  }
            catch (Exception ex)
       {
 MessageBox.Show($"Giriş yapılırken bir hata oluştu: {ex.Message}", "Hata", 
        MessageBoxButtons.OK, MessageBoxIcon.Error);
   }
            finally
            {
           btnGiris.Enabled = true;
        Cursor = Cursors.Default;
            }
        }

 protected override void OnFormClosing(FormClosingEventArgs e)
     {
    if (this.DialogResult != DialogResult.OK && 
  MessageBox.Show("Uygulamadan çıkmak istediğinize emin misiniz?", "Çıkış", 
          MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
        {
         e.Cancel = true;
        }
   base.OnFormClosing(e);
      }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db?.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}