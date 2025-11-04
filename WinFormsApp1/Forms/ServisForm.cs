using System;
using System.Windows.Forms;
using System.Linq;
using WinFormsApp1.Models;
using Microsoft.EntityFrameworkCore;
using System.Drawing;

namespace WinFormsApp1
{
    public class ServisForm : Form
    {
     private TeknikServisContext db = new TeknikServisContext();
        private DataGridView dgvServisler;
        private Button btnYeniKayit;
        private TextBox txtArama;

        public ServisForm()
        {
       InitializeServisForm();
        }

   private void InitializeServisForm()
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
       Text = "Servis Kayýtlarý",
                Font = new Font("Segoe UI", 16, FontStyle.Regular),
       AutoSize = true,
             Location = new Point(10, 15)
   };

            btnYeniKayit = new Button
{
    Text = "? Yeni Kayýt",
                Size = new Size(120, 40),
FlatStyle = FlatStyle.Flat,
           Font = new Font("Segoe UI", 10),
      BackColor = Color.FromArgb(52, 73, 94),
        ForeColor = Color.White,
     Location = new Point(topPanel.Width - 140, 10)
            };
         btnYeniKayit.FlatAppearance.BorderSize = 0;
   btnYeniKayit.Click += BtnYeniKayit_Click;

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
                PlaceholderText = "?? Ara..."
     };
txtArama.TextChanged += TxtArama_TextChanged;

 // DataGridView
            dgvServisler = new DataGridView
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

 dgvServisler.DefaultCellStyle.Font = new Font("Segoe UI", 10);
         dgvServisler.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvServisler.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(52, 73, 94);
            dgvServisler.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
 dgvServisler.ColumnHeadersHeight = 40;

            dgvServisler.Columns.AddRange(new DataGridViewColumn[]
            {
   new DataGridViewTextBoxColumn { Name = "ServisID", HeaderText = "Servis No", Width = 80 },
         new DataGridViewTextBoxColumn { Name = "MusteriAdi", HeaderText = "Müþteri", Width = 150 },
       new DataGridViewTextBoxColumn { Name = "CihazBilgisi", HeaderText = "Cihaz", Width = 150 },
         new DataGridViewTextBoxColumn { Name = "Teknisyen", HeaderText = "Teknisyen", Width = 150 },
          new DataGridViewTextBoxColumn { Name = "Durum", HeaderText = "Durum", Width = 100 },
     new DataGridViewTextBoxColumn { Name = "GirisTarihi", HeaderText = "Giriþ Tarihi", Width = 120 },
    new DataGridViewButtonColumn { Name = "Detay", HeaderText = "", Text = "??? Görüntüle", UseColumnTextForButtonValue = true, Width = 80 }
       });

       dgvServisler.CellClick += DgvServisler_CellClick;

          // Kontrolleri forma ekle
          topPanel.Controls.AddRange(new Control[] { lblBaslik, btnYeniKayit });
   searchPanel.Controls.Add(txtArama);
       this.Controls.AddRange(new Control[] { topPanel, searchPanel, dgvServisler });

      LoadServisler();
        }

     private void TxtArama_TextChanged(object sender, EventArgs e)
        {
   LoadServisler(txtArama.Text);
        }

        private void LoadServisler(string aramaMetni = "")
 {
            var query = db.ServisKayitlari
     .Include(s => s.Musteri)
   .Include(s => s.Cihaz)
                .Include(s => s.Personel)
      .AsQueryable();

      if (!string.IsNullOrWhiteSpace(aramaMetni))
      {
     aramaMetni = aramaMetni.ToLower();
       query = query.Where(s =>
           s.Musteri.Ad.ToLower().Contains(aramaMetni) ||
    s.Musteri.Soyad.ToLower().Contains(aramaMetni) ||
           s.Cihaz.Marka.ToLower().Contains(aramaMetni) ||
     s.Durum.ToLower().Contains(aramaMetni)
         );
            }

         var servisler = query.Select(s => new
   {
        s.ServisID,
           MusteriAdi = s.Musteri.Ad + " " + s.Musteri.Soyad,
          CihazBilgisi = s.Cihaz.Marka + " " + s.Cihaz.Model,
Teknisyen = s.Personel.Ad + " " + s.Personel.Soyad,
    s.Durum,
         s.GirisTarihi
            })
            .OrderByDescending(s => s.ServisID)
     .ToList();

  dgvServisler.DataSource = servisler;

       // Durum hücresini renklendirme
            foreach (DataGridViewRow row in dgvServisler.Rows)
   {
     var durumCell = row.Cells["Durum"];
            switch (durumCell.Value.ToString().ToLower())
      {
   case "beklemede":
      durumCell.Style.BackColor = Color.FromArgb(255, 241, 184);
         durumCell.Style.ForeColor = Color.FromArgb(146, 111, 12);
       break;
           case "iþlemde":
      durumCell.Style.BackColor = Color.FromArgb(186, 210, 253);
              durumCell.Style.ForeColor = Color.FromArgb(36, 97, 255);
       break;
          case "tamamlandý":
 durumCell.Style.BackColor = Color.FromArgb(187, 247, 208);
           durumCell.Style.ForeColor = Color.FromArgb(21, 128, 61);
 break;
       }
 }
        }

        private void BtnYeniKayit_Click(object sender, EventArgs e)
        {
            var servisKayitForm = new ServisKayitForm();
         servisKayitForm.ShowDialog();
   LoadServisler();
        }

        private void DgvServisler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex == dgvServisler.Columns["Detay"].Index)
            {
      var servisId = (int)dgvServisler.Rows[e.RowIndex].Cells["ServisID"].Value;
           var servisDetayForm = new ServisDetayForm(servisId);
      servisDetayForm.ShowDialog();
        LoadServisler();
    }
   }
    }

    // ServisKayitForm ve ServisDetayForm sýnýflarýný da benzer þekilde modern tasarýmla oluþturacaðýz
}