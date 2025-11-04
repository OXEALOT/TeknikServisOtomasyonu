using System;
using System.Windows.Forms;
using System.Drawing;
using System.Linq;
using WinFormsApp1.Models;
using Microsoft.EntityFrameworkCore;

namespace WinFormsApp1
{
  public class OdemeForm : Form
    {
        private TeknikServisContext db = new TeknikServisContext();
        private DataGridView dgvOdemeler;
        private TextBox txtArama;
  private ComboBox cmbServis;
  private NumericUpDown nudOdemeMiktari;
        private ComboBox cmbOdemeTuru;
        private TextBox txtAciklama;

 public OdemeForm()
      {
      InitializeOdemeForm();
     }

     private void InitializeOdemeForm()
        {
         this.BackColor = Color.White;
            this.Padding = new Padding(20);

// Üst panel
var topPanel = new Panel
         {
       Dock = DockStyle.Top,
 Height = 60,
       Padding = new Padding(10)
};

  var lblBaslik = new Label
   {
            Text = "Ödemeler",
      Font = new Font("Segoe UI", 16, FontStyle.Regular),
         AutoSize = true,
                Location = new Point(10, 15)
   };

        var btnYeniOdeme = new Button
            {
    Text = "＋ Yeni Ödeme",
  Size = new Size(120, 40),
           FlatStyle = FlatStyle.Flat,
    Font = new Font("Segoe UI", 10),
 BackColor = Color.FromArgb(52, 73, 94),
                ForeColor = Color.White,
              Location = new Point(this.ClientSize.Width - 140, 10)
         };
       btnYeniOdeme.FlatAppearance.BorderSize = 0;
    btnYeniOdeme.Click += BtnYeniOdeme_Click;

     // Arama paneli
    var searchPanel = new Panel
         {
     Dock = DockStyle.Top,
 Height = 50,
  Padding = new Padding(10)
     };

            txtArama = new TextBox
          {
           Size = new Size(300, 30),
    Location = new Point(10, 10),
 Font = new Font("Segoe UI", 12),
PlaceholderText = "🔍 Ödeme Ara..."
       };
  txtArama.TextChanged += TxtArama_TextChanged;

            // Ödeme paneli (sağ taraf)
  var rightPanel = new Panel
   {
              Dock = DockStyle.Right,
        Width = 300,
    Padding = new Padding(10),
      BackColor = Color.FromArgb(245, 245, 245)
        };

   var grpOdeme = new GroupBox
     {
        Text = "Yeni Ödeme",
                Dock = DockStyle.Top,
   Height = 400,
     Padding = new Padding(10)
  };

     // Servis seçimi
 var lblServis = new Label { Text = "Servis Kaydı:", AutoSize = true };
            cmbServis = new ComboBox
     {
    Width = 250,
           DropDownStyle = ComboBoxStyle.DropDownList,
     Font = new Font("Segoe UI", 10)
  };

  // Ödeme miktarı
       var lblOdemeMiktari = new Label { Text = "Ödeme Miktarı:", AutoSize = true };
        nudOdemeMiktari = new NumericUpDown
   {
                Width = 250,
      Font = new Font("Segoe UI", 10),
     Maximum = 1000000,
         DecimalPlaces = 2
};

            // Ödeme türü
     var lblOdemeTuru = new Label { Text = "Ödeme Türü:", AutoSize = true };
          cmbOdemeTuru = new ComboBox
     {
     Width = 250,
 DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 10)
         };
            cmbOdemeTuru.Items.AddRange(new object[] { "Nakit", "Kredi Kartı", "Havale/EFT" });

  // Açıklama
        var lblAciklama = new Label { Text = "Açıklama:", AutoSize = true };
    txtAciklama = new TextBox
      {
        Width = 250,
   Height = 60,
Multiline = true,
              Font = new Font("Segoe UI", 10)
            };

          // Kaydet butonu
            var btnKaydet = new Button
 {
                Text = "Ödeme Al",
                Width = 250,
           Height = 40,
     FlatStyle = FlatStyle.Flat,
         BackColor = Color.FromArgb(52, 73, 94),
        ForeColor = Color.White,
      Font = new Font("Segoe UI", 10)
    };
            btnKaydet.FlatAppearance.BorderSize = 0;
            btnKaydet.Click += BtnEkle_Click;

       // DataGridView
        dgvOdemeler = new DataGridView
    {
  Dock = DockStyle.Fill,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
    MultiSelect = false,
          BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false,
    AllowUserToAddRows = false,
     AutoGenerateColumns = false
            };

       dgvOdemeler.DefaultCellStyle.Font = new Font("Segoe UI", 10);
            dgvOdemeler.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvOdemeler.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(52, 73, 94);
            dgvOdemeler.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvOdemeler.ColumnHeadersHeight = 40;

    dgvOdemeler.Columns.AddRange(new DataGridViewColumn[]
          {
 new DataGridViewTextBoxColumn { Name = "OdemeID", HeaderText = "Ödeme No", Width = 80 },
     new DataGridViewTextBoxColumn { Name = "MusteriAdi", HeaderText = "Müşteri", Width = 150 },
    new DataGridViewTextBoxColumn { Name = "OdemeMiktari", HeaderText = "Miktar", Width = 100 },
                new DataGridViewTextBoxColumn { Name = "OdemeTuru", HeaderText = "Ödeme Türü", Width = 100 },
       new DataGridViewTextBoxColumn { Name = "OdemeTarihi", HeaderText = "Tarih", Width = 120 },
       new DataGridViewButtonColumn { Name = "Detay", HeaderText = "", Text = "👁️ Görüntüle", UseColumnTextForButtonValue = true, Width = 80 }
   });

            dgvOdemeler.CellClick += DgvOdemeler_CellClick;

     // Kontrolleri panellere ekle
 var controls = new Control[]
            {
   lblServis, cmbServis,
     lblOdemeMiktari, nudOdemeMiktari,
  lblOdemeTuru, cmbOdemeTuru,
       lblAciklama, txtAciklama,
          btnKaydet
            };

  int y = 30;
    foreach (var control in controls)
   {
         control.Location = new Point(control is Label ? 10 : 20, y);
         if (control is Label) y += 25;
          else y += 35;
        grpOdeme.Controls.Add(control);
      }

            // Ana panelleri forma ekle
            topPanel.Controls.AddRange(new Control[] { lblBaslik, btnYeniOdeme });
 searchPanel.Controls.Add(txtArama);
   rightPanel.Controls.Add(grpOdeme);
     this.Controls.AddRange(new Control[] { topPanel, searchPanel, rightPanel, dgvOdemeler });

       LoadServisler();
          LoadOdemeler();
        }

        private void TxtArama_TextChanged(object sender, EventArgs e)
        {
            LoadOdemeler(txtArama.Text);
        }

        private void BtnYeniOdeme_Click(object sender, EventArgs e)
        {
            // Form kontrollerini temizle
            cmbServis.SelectedIndex = -1;
            nudOdemeMiktari.Value = 0;
       cmbOdemeTuru.SelectedIndex = -1;
    txtAciklama.Clear();
        }

    private void LoadServisler()
     {
      var servisler = db.ServisKayitlari
 .Include(s => s.Musteri)
   .Where(s => !s.CikisTarihi.HasValue || s.ToplamTutar > s.Odemeler.Sum(o => o.OdemeMiktari))
    .Select(s => new
             {
         s.ServisID,
     Bilgi = $"{s.Musteri.Ad} {s.Musteri.Soyad} - {s.GirisTarihi:dd.MM.yyyy} - Kalan: {(s.ToplamTutar - s.Odemeler.Sum(o => o.OdemeMiktari)):C}"
    })
      .OrderByDescending(s => s.ServisID)
       .ToList();

            cmbServis.DataSource = servisler;
            cmbServis.DisplayMember = "Bilgi";
            cmbServis.ValueMember = "ServisID";
      }

        private void LoadOdemeler(string aramaMetni = "")
        {
        var query = db.Odemeler
      .Include(o => o.ServisKayit)
    .ThenInclude(s => s.Musteri)
                .AsQueryable();

   if (!string.IsNullOrWhiteSpace(aramaMetni))
        {
     aramaMetni = aramaMetni.ToLower();
        query = query.Where(o =>
  o.ServisKayit.Musteri.Ad.ToLower().Contains(aramaMetni) ||
         o.ServisKayit.Musteri.Soyad.ToLower().Contains(aramaMetni) ||
    o.OdemeTuru.ToLower().Contains(aramaMetni)
        );
            }

 var odemeler = query
           .Select(o => new
       {
       o.OdemeID,
         MusteriAdi = o.ServisKayit.Musteri.Ad + " " + o.ServisKayit.Musteri.Soyad,
        o.OdemeMiktari,
       o.OdemeTuru,
   o.OdemeTarihi,
     o.Aciklama
          })
      .OrderByDescending(o => o.OdemeTarihi)
 .ToList();

            dgvOdemeler.DataSource = odemeler;
    }

        private void BtnEkle_Click(object sender, EventArgs e)
        {
         if (cmbServis.SelectedValue == null || nudOdemeMiktari.Value <= 0 || string.IsNullOrWhiteSpace(cmbOdemeTuru.Text))
            {
             MessageBox.Show("Lütfen tüm alanları doldurun!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    return;
            }

  try
       {
      var odeme = new Odeme
      {
          ServisID = (int)cmbServis.SelectedValue,
       OdemeMiktari = nudOdemeMiktari.Value,
          OdemeTuru = cmbOdemeTuru.Text,
      Aciklama = txtAciklama.Text,
         OdemeTarihi = DateTime.Now
       };

   db.Odemeler.Add(odeme);
        db.SaveChanges();
         LoadOdemeler();
        LoadServisler();

      MessageBox.Show("Ödeme başarıyla kaydedildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
 BtnYeniOdeme_Click(null, null);
      }
catch (Exception ex)
            {
    MessageBox.Show($"Ödeme kaydedilirken bir hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
   }

     private void DgvOdemeler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
       if (e.RowIndex >= 0 && e.ColumnIndex == dgvOdemeler.Columns["Detay"].Index)
            {
                var odemeId = (int)dgvOdemeler.Rows[e.RowIndex].Cells["OdemeID"].Value;
            var odemeDetayForm = new OdemeDetayForm(odemeId);
      odemeDetayForm.ShowDialog();
            }
        }
    }
}