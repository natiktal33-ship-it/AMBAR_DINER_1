// ЗАМЕНИ эти две строки:
using AMBAR_DINER.Models;
using AMBAR_DINER.Repositories;

using System;
using System.Windows.Forms;

namespace AMBAR_DINER.Views
{
    public partial class AMBAR : Form
    {
        public AMBAR()
        {
            InitializeComponent();
        }

        private void cyberButton1_Click(object sender, EventArgs e)
        {
            try
            {
                // Исправлено: создаем объект Ambar из правильного пространства имен
                var newAmbar = new AMBAR_DINER.Models.Ambar
                {
                    KATEGORIYAID = 1,
                    FIRMAID = 1,
                    VAHIDID = 1,
                    MALINADI = txtMALINADI.Text,
                    BARKOD = txtBARKOD.Text,
                    QIYMET = decimal.TryParse(txtQIYMET.Text, out decimal p) ? p : 0,
                    MIQDAR = decimal.TryParse(txtMIQDAR.Text, out decimal m) ? m : 0,
                    GIRISHTARIXI = dtpGIRISHTARIXI.Value,
                    BITMETARIXI = dtpBITMETARIXI.Value,
                    STATUS = txtSTATUS.Text
                };

                // Исправлено: передаем созданный объект newAmbar, а не тип
                AmbarRepository repo = new AmbarRepository();
                repo.Add(newAmbar);  // ✅ Было: repo.Add(AmbarRepository) - неверно

                MessageBox.Show("Məhsul uğurla əlavə edildi!", "Məlumat",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Xəta: " + ex.Message, "Xəta",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}