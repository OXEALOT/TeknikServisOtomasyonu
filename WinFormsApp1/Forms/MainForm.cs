using System;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;

namespace WinFormsApp1
{
    public class MainForm : Form
    {
        private Panel sidebarPanel;
        private Panel contentPanel;
        private Button activeButton;
        private Form activeForm;
     private Label lblKullanici;
 private Label lblPozisyon;
  private Dictionary<string, Form> formInstances = new Dictionary<string, Form>();

        public MainForm()
        {
            if (LoginForm.GirisYapanPersonel == null)
            {
          MessageBox.Show("Oturum açılmamış!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
       Application.Exit();
     return;
            }

            InitializeMainForm();
  }

     private void InitializeMainForm()
        {
  this.Text = "Teknik Servis Otomasyonu";
            this.Size = new Size(1200, 800);
            this.StartPosition = FormStartPosition.CenterScreen;
    this.WindowState = FormWindowState.Maximized;
            this.BackColor = Color.White;

            
     var topPanel = new Panel
   {
         Dock = DockStyle.Top,
    Height = 60,
   BackColor = Color.FromArgb(52, 73, 94),
 Padding = new Padding(10)
            };

    lblKullanici = new Label
        {
       Text = $"👤 {LoginForm.GirisYapanPersonel.Ad} {LoginForm.GirisYapanPersonel.Soyad}",
        ForeColor = Color.White,
          Font = new Font("Segoe UI", 12, FontStyle.Regular),
         AutoSize = true,
                Location = new Point(20, 10)
            };

     lblPozisyon = new Label
     {
        Text = $"📋 {LoginForm.GirisYapanPersonel.Pozisyon}",
    ForeColor = Color.FromArgb(200, 200, 200),
        Font = new Font("Segoe UI", 10, FontStyle.Regular),
     AutoSize = true,
            Location = new Point(20, 35)
   };

  var btnCikis = new Button
  {
      Text = "Çıkış Yap",
     Size = new Size(100, 35),
           FlatStyle = FlatStyle.Flat,
        BackColor = Color.FromArgb(72, 93, 114),
              ForeColor = Color.White,
     Font = new Font("Segoe UI", 10),
     Location = new Point(this.ClientSize.Width - 120, 12),
         Cursor = Cursors.Hand
  };
            btnCikis.FlatAppearance.BorderSize = 0;
       btnCikis.Click += BtnCikis_Click;

// Sidebar Panel
 sidebarPanel = new Panel
 {
         BackColor = Color.FromArgb(52, 73, 94),
    Dock = DockStyle.Left,
         Width = 220,
   Padding = new Padding(10)
      };

   // Content Panel
            contentPanel = new Panel
            {
     Dock = DockStyle.Fill,
    BackColor = Color.White
            };

      // Kategorileri oluştur
        var menuItems = new List<(string Title, (string Text, Action Click)[] Buttons)>();

            // Yetkiye göre menü öğelerini ekle
            if (LoginForm.GirisYapanPersonel.Pozisyon == "Admin")
            {
                menuItems.Add(("👥 Müşteri İşlemleri", new (string Text, Action Click)[] {
                    ("Müşteri Listesi", () => OpenForm("MusteriForm", () => new MusteriForm()))
                }));

                menuItems.Add(("🔧 Servis İşlemleri", new (string Text, Action Click)[] {
                    ("Servis Kayıtları", () => OpenForm("ServisForm", () => new ServisForm())),
                    ("Yeni Servis Kaydı", () => OpenForm("ServisKayitForm", () => new ServisKayitForm()))
                }));

                menuItems.Add(("📅 Randevu İşlemleri", new (string Text, Action Click)[] {
                    ("Randevu Yönetimi", () => OpenForm("RandevuForm", () => new RandevuForm()))
                }));

                menuItems.Add(("📦 Stok İşlemleri", new (string Text, Action Click)[] {
                    ("Yedek Parça Yönetimi", () => OpenForm("YedekParcaForm", () => new YedekParcaForm())),
                    ("Cihaz Yönetimi", () => OpenForm("CihazForm", () => new CihazForm())),
                    ("Kronik Sorunlar", () => OpenForm("KronikSorunlarForm", () => new KronikSorunlarForm()))
                }));

                menuItems.Add(("💰 Muhasebe İşlemleri", new (string Text, Action Click)[] {
                    ("Ödeme İşlemleri", () => OpenForm("OdemeForm", () => new OdemeForm()))
                }));

                menuItems.Add(("👤 Personel İşlemleri", new (string Text, Action Click)[] {
                    ("Personel Yönetimi", () => OpenForm("PersonelForm", () => new PersonelForm()))
                }));

                menuItems.Add(("🔧 Teknisyen İşlemleri", new (string Text, Action Click)[] {
                    ("Teknisyen Yönetimi", () => OpenForm("TeknisyenForm", () => new TeknisyenForm()))
                    
                }));
                menuItems.Add(("Rapor İşlemleri", new (string Text, Action Click)[] {
                    ("Raporlama", () => OpenForm("RaporlamaForm", () => new RaporlamaForm()))
                }));


            }
            else if (LoginForm.GirisYapanPersonel.Pozisyon == "Yönetici")
            {
                menuItems.Add(("👥 Müşteri İşlemleri", new (string Text, Action Click)[] {
                    ("Müşteri Listesi", () => OpenForm("MusteriForm", () => new MusteriForm()))
                }));

                menuItems.Add(("🔧 Servis İşlemleri", new (string Text, Action Click)[] {
                    ("Servis Kayıtları", () => OpenForm("ServisForm", () => new ServisForm())),
                    ("Yeni Servis Kaydı", () => OpenForm("ServisKayitForm", () => new ServisKayitForm()))
                }));

                menuItems.Add(("📅 Randevu İşlemleri", new (string Text, Action Click)[] {
                    ("Randevu Yönetimi", () => OpenForm("RandevuForm", () => new RandevuForm()))
                }));

                menuItems.Add(("📦 Stok İşlemleri", new (string Text, Action Click)[] {
                    ("Yedek Parça Yönetimi", () => OpenForm("YedekParcaForm", () => new YedekParcaForm())),
                    ("Cihaz Yönetimi", () => OpenForm("CihazForm", () => new CihazForm())),
                    ("Kronik Sorunlar", () => OpenForm("KronikSorunlarForm", () => new KronikSorunlarForm()))
                }));

                menuItems.Add(("💰 Muhasebe İşlemleri", new (string Text, Action Click)[] {
                    ("Ödeme İşlemleri", () => OpenForm("OdemeForm", () => new OdemeForm()))
                }));

                menuItems.Add(("👤 Personel İşlemleri", new (string Text, Action Click)[] {
                    ("Personel Yönetimi", () => OpenForm("PersonelForm", () => new PersonelForm()))
                }));
                menuItems.Add(("📅 Randevu İşlemleri", new (string Text, Action Click)[] {
                    ("Randevu Yönetimi", () => OpenForm("RandevuForm", () => new RandevuForm()))
                }));



            }
            else if (LoginForm.GirisYapanPersonel.Pozisyon == "Teknisyen")
            {
                menuItems.Add(("🔧 Servis İşlemleri", new (string Text, Action Click)[] {
                    ("Servis Kayıtları", () => OpenForm("ServisForm", () => new ServisForm())),
                    ("Yeni Servis Kaydı", () => OpenForm("ServisKayitForm", () => new ServisKayitForm())),
                }));

                menuItems.Add(("📦 Stok İşlemleri", new (string Text, Action Click)[] {
                    ("Yedek Parça Yönetimi", () => OpenForm("YedekParcaForm", () => new YedekParcaForm())),
                    ("Cihaz Yönetimi", () => OpenForm("CihazForm", () => new CihazForm())),
                    ("Kronik Sorunlar", () => OpenForm("KronikSorunlarForm", () => new KronikSorunlarForm()))
                }));
                menuItems.Add(("📅 Randevu İşlemleri", new (string Text, Action Click)[] {
                    ("Randevu Yönetimi", () => OpenForm("RandevuForm", () => new RandevuForm()))
                }));

            }

            else if (LoginForm.GirisYapanPersonel.Pozisyon == "Kasa")
            {
                menuItems.Add(("💰 Muhasebe İşlemleri", new (string Text, Action Click)[] {
                    ("Ödeme İşlemleri", () => OpenForm("OdemeForm", () => new OdemeForm()))
                }));

                menuItems.Add(("🔧 Servis İşlemleri", new (string Text, Action Click)[] {
                    ("Servis Kayıtları", () => OpenForm("ServisForm", () => new ServisForm())),
                    ("Yeni Servis Kaydı", () => OpenForm("ServisKayitForm", () => new ServisKayitForm()))
                }));
                
                menuItems.Add(("👥 Müşteri İşlemleri", new (string Text, Action Click)[] {
                    ("Müşteri Listesi", () => OpenForm("MusteriForm", () => new MusteriForm()))
                }));
                
                menuItems.Add(("📅 Randevu İşlemleri", new (string Text, Action Click)[] {
                    ("Randevu Yönetimi", () => OpenForm("RandevuForm", () => new RandevuForm()))
                }));

            }
            foreach (var item in menuItems)
                {
                    var panel = CreateCategoryPanel(item.Title, item.Buttons);
                    sidebarPanel.Controls.Add(panel);
                }

     // Panel konumu vs
       topPanel.Controls.AddRange(new Control[] { lblKullanici, lblPozisyon, btnCikis });
  this.Controls.AddRange(new Control[] { topPanel, sidebarPanel, contentPanel });

 
            this.Resize += (s, e) => 
            {
    btnCikis.Location = new Point(this.ClientSize.Width - 120, 12);
        };
 }

        private Panel CreateCategoryPanel(string title, (string Text, Action Click)[] buttons)
        {
  var panel = new Panel
            {
                Dock = DockStyle.Top,
       AutoSize = true,
           Padding = new Padding(5)
            };

            var titlePanel = new Panel
            {
 Dock = DockStyle.Top,
        Height = 40,
        Cursor = Cursors.Hand
    };

    var titleLabel = new Label
    {
        Text = title,
        ForeColor = Color.White,
        Font = new Font("Segoe UI", 12, FontStyle.Bold),
 AutoSize = true,
        Location = new Point(10, 10)
    };

    var arrowLabel = new Label
    {
    Text = "▼", // Down arrow
        ForeColor = Color.White,
        Font = new Font("Segoe UI", 12, FontStyle.Bold),
        AutoSize = true,
        Location = new Point(190, 10)
    };

    var buttonsPanel = new Panel
    {
        Dock = DockStyle.Top,
AutoSize = true,
     Padding = new Padding(10, 5, 10, 5),
        Visible = true 
    };

    
    titlePanel.Click += (s, e) =>
    {
        buttonsPanel.Visible = !buttonsPanel.Visible;
     arrowLabel.Text = buttonsPanel.Visible ? "▼" : "▶"; 
  };

    
    titlePanel.MouseEnter += (s, e) => titlePanel.BackColor = Color.FromArgb(62, 83, 104);
    titlePanel.MouseLeave += (s, e) => titlePanel.BackColor = Color.Transparent;

    foreach (var (Text, Click) in buttons)
    {
        var btn = new Button
        {
       Text = Text,
            Dock = DockStyle.Top,
        Height = 40,
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(52, 73, 94),
            ForeColor = Color.White,
   Font = new Font("Segoe UI", 10),
          TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(20, 0, 0, 0),
     Margin = new Padding(0, 2, 0, 2),
    Cursor = Cursors.Hand
        };

        btn.FlatAppearance.BorderSize = 0;
        btn.Click += (s, e) =>
  {
            if (activeButton != null)
       activeButton.BackColor = Color.FromArgb(52, 73, 94);

            btn.BackColor = Color.FromArgb(72, 93, 114);
        activeButton = btn;
            Click();
        };

        
        btn.MouseEnter += (s, e) =>
   {
            if (btn != activeButton)
     btn.BackColor = Color.FromArgb(62, 83, 104);
        };
        btn.MouseLeave += (s, e) =>
        {
          if (btn != activeButton)
            btn.BackColor = Color.FromArgb(52, 73, 94);
        };

        buttonsPanel.Controls.Add(btn);
    }

    titlePanel.Controls.AddRange(new Control[] { titleLabel, arrowLabel });
    panel.Controls.AddRange(new Control[] { buttonsPanel, titlePanel });
  return panel;
}

  private void OpenForm(string formKey, Func<Form> createForm)
        {
    if (activeForm != null)
    {
        activeForm.Hide();
    }

    Form form;
    if (!formInstances.ContainsKey(formKey) || formInstances[formKey].IsDisposed)
    {
        formInstances.Remove(formKey); // Remove if exists and disposed
        form = createForm();
        form.FormBorderStyle = FormBorderStyle.None;
        form.TopLevel = false;
        form.StartPosition = FormStartPosition.Manual;
        form.FormClosed += (s, e) =>
        {
            if (formInstances.ContainsKey(formKey))
            {
                formInstances.Remove(formKey);
            }
        };
        contentPanel.Controls.Add(form);
        formInstances[formKey] = form;
        
        // Formu merkeze hizala
        CenterFormInPanel(form);
        
        // Panel boyutu değiştiğinde formu tekrar hizala
        contentPanel.Resize -= ContentPanel_Resize;
        contentPanel.Resize += ContentPanel_Resize;
    }
    else
    {
        form = formInstances[formKey];
        CenterFormInPanel(form);
    }

    activeForm = form;
    activeForm.Show();
    activeForm.BringToFront();
}

        private void CenterFormInPanel(Form form)
        {
            if (form != null && contentPanel != null)
            {
                form.Location = new Point(
                    (contentPanel.Width - form.Width) / 2,
                    (contentPanel.Height - form.Height) / 2
                );
            }
        }

        private void ContentPanel_Resize(object sender, EventArgs e)
        {
            if (activeForm != null && !activeForm.IsDisposed)
            {
                CenterFormInPanel(activeForm);
            }
        }

        private void BtnCikis_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Çıkış yapmak istediğinize emin misiniz?", "Çıkış", 
       MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Application.Restart();
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing &&
   MessageBox.Show("Uygulamadan çıkmak istediğinize emin misiniz?", "Çıkış", 
       MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
 {
 e.Cancel = true;
            }
            base.OnFormClosing(e);
   }
    }
}