using System;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
      InitializeComponent();
            InitializeMainMenu();
 }

  private void InitializeMainMenu()
 {
this.Text = "Teknik Servis Otomasyonu - Ana Menü";
      this.Size = new System.Drawing.Size(800, 600);
            this.StartPosition = FormStartPosition.CenterScreen;

  // Ana menü butonlarý
            var btnMusteri = new Button
     {
           Text = "Müþteri Ýþlemleri",
                Location = new System.Drawing.Point(50, 50),
   Size = new System.Drawing.Size(200, 40)
    };
     btnMusteri.Click += (s, e) => 
            {
    var musteriForm = new MusteriForm();
  musteriForm.Show();
      };

      var btnServis = new Button
    {
                Text = "Servis Kayýtlarý",
       Location = new System.Drawing.Point(50, 100),
            Size = new System.Drawing.Size(200, 40)
            };
         btnServis.Click += (s, e) => 
            {
    var servisForm = new ServisForm();
                servisForm.Show();
            };

 var btnCihaz = new Button
         {
      Text = "Cihaz Ýþlemleri",
      Location = new System.Drawing.Point(50, 150),
        Size = new System.Drawing.Size(200, 40)
   };
          btnCihaz.Click += (s, e) => 
            {
                var cihazForm = new CihazForm();
 cihazForm.Show();
      };

            var btnYedekParca = new Button
            {
         Text = "Yedek Parça Yönetimi",
         Location = new System.Drawing.Point(50, 200),
   Size = new System.Drawing.Size(200, 40)
            };
          btnYedekParca.Click += (s, e) => 
        {
   var yedekParcaForm = new YedekParcaForm();
  yedekParcaForm.Show();
            };

       var btnRandevu = new Button
    {
          Text = "Randevu Ýþlemleri",
     Location = new System.Drawing.Point(50, 250),
 Size = new System.Drawing.Size(200, 40)
       };
     btnRandevu.Click += (s, e) => 
          {
                var randevuForm = new RandevuForm();
      randevuForm.Show();
            };

        var btnPersonel = new Button
{
  Text = "Personel Yönetimi",
    Location = new System.Drawing.Point(50, 300),
      Size = new System.Drawing.Size(200, 40)
   };
            btnPersonel.Click += (s, e) => 
            {
     var personelForm = new PersonelForm();
                personelForm.Show();
          };

        var btnOdeme = new Button
            {
          Text = "Ödeme Ýþlemleri",
  Location = new System.Drawing.Point(50, 350),
       Size = new System.Drawing.Size(200, 40)
   };
            btnOdeme.Click += (s, e) => 
{
         var odemeForm = new OdemeForm();
       odemeForm.Show();
       };

 // Butonlarý forma ekle
     this.Controls.AddRange(new Control[] 
            { 
btnMusteri, 
        btnServis, 
       btnCihaz, 
       btnYedekParca, 
        btnRandevu, 
     btnPersonel, 
           btnOdeme 
            });
        }
    }
}
