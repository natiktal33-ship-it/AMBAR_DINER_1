using AMBAR_DINER.Data;
using AMBAR_DINER.Models;
using AMBAR_DINER.Repositories;
using AMBAR_DINER.Services;
using System;
using System.Data;
using System.Windows.Forms;

namespace AMBAR_DINER.Views
{
    public partial class TRANSFER : Form
    {
        private TransferRepository _transferRepo;
        private TransferService _transferService;
        private int? _selectedId = null;

        public TRANSFER()
        {
            InitializeComponent();
            _transferRepo = new TransferRepository();
            _transferService = new TransferService();
            LoadCombolars();
            LoadData();
        }

        private void LoadCombolars()
        {
            // TODO: Заполнить cmbFilial из таблицы FILIALLAR
            // TODO: Заполнить cmbMehsul из таблицы AMBAR
        }

        private void LoadData()
        {
            dgvTRANSFER.DataSource = null;
            dgvTRANSFER.DataSource = _transferRepo.GetAllTransfers();
        }

        private void CalculateTotal()
        {
            if (decimal.TryParse(txtMiqdar.Text, out decimal qty) &&
                decimal.TryParse(txtSatisQiymeti.Text, out decimal price))
            {
                txtMebleh.Text = (qty * price).ToString("N2");
            }
        }

        private void txtMiqdar_TextChanged(object sender, EventArgs e) => CalculateTotal();
        private void txtSatisQiymeti_TextChanged(object sender, EventArgs e) => CalculateTotal();

        private void btnElaveEt_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbFilial.SelectedValue == null || cmbMehsul.SelectedValue == null)
                {
                    MessageBox.Show("Filial və Mehsul seçin!");
                    return;
                }

                if (!decimal.TryParse(txtMiqdar.Text, out decimal miqdar) || miqdar <= 0)
                {
                    MessageBox.Show("Düzgün miqdar daxil edin!");
                    return;
                }

                if (!decimal.TryParse(txtSatisQiymeti.Text, out decimal satis) || satis <= 0)
                {
                    MessageBox.Show("Düzgün satış qiyməti daxil edin!");
                    return;
                }

                var transfer = new TransferModel
                {
                    FilialId = (int)cmbFilial.SelectedValue,
                    MehsulId = (int)cmbMehsul.SelectedValue,
                    Miqdar = miqdar,
                    AlisQiymeti = 0, // TODO: взять из AMBAR по MehsulId
                    SatisQiymeti = satis,
                    Tarixi = dtpTarixi.Value,
                    Mebleh = miqdar * satis
                };

                _transferService.ExecuteTransfer(transfer);
                LoadData();
                ClearForm();
                MessageBox.Show("Transfer uğurla tamamlandı!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Xəta: " + ex.Message);
            }
        }

        private void btnRedaktor_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Transfer redaktə edilə bilməz. Silib yenidən əlavə edin.");
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (!_selectedId.HasValue) return;

            if (MessageBox.Show("Silmək istəyirsiniz?", "Təsdiq", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                // TODO: Delete logic
                LoadData();
                ClearForm();
            }
        }

        private void btnAxtar_Click(object sender, EventArgs e)
        {
            // TODO: Search logic
        }

        private void btnGeri_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgvTRANSFER_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvTRANSFER.Rows[e.RowIndex];
                _selectedId = (int)row.Cells["ID"].Value;
                txtID.Text = _selectedId.ToString();
                // TODO: заполнить остальные поля
            }
        }

        private void ClearForm()
        {
            _selectedId = null;
            txtID.Clear();
            txtMiqdar.Clear();
            txtSatisQiymeti.Clear();
            txtMebleh.Clear();
            cmbFilial.SelectedIndex = -1;
            cmbMehsul.SelectedIndex = -1;
            dtpTarixi.Value = DateTime.Now;
        }
    }
}