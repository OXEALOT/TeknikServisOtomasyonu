using System;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;

namespace WinFormsApp1.Helpers
{
    public static class DatabaseConnectionHelper
    {
        public static bool EnsureConnection(DbContext db, Form owner)
        {
            try
            {
                return db.Database.CanConnect();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Veritabaný baðlantýsý kurulamadý: {ex.Message}",
                    "Baðlantý Hatasý",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return false;
            }
        }
    }
}
