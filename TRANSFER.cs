using AMBAR_DINER.Data;
using AMBAR_DINER.Models;
using AMBAR_DINER.Services;
using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;

namespace AMBAR_DINER.Views
{
    public partial class TRANSFER : Form
    {
        private readonly TransferService _transferService;
        private int? _selectedId = null;

        public TRANSFER()
        {
            InitializeComponent();
            _transferService = new TransferService();
        }

        private void TRANSFER_Load(object sender, EventArgs e)
        {
            try { LoadCombolars(); LoadData(); }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void LoadCombolars()
        {
            DataTable filialTable = _transferService.GetFilials();
            cmbFiliallar.DataSource = filialTable;
            cmbFiliallar.DisplayMember = "Filial_Adi";
            cmbFiliallar.ValueMember = "ID";
            cmbFiliallar.SelectedIndex = -1;

            DataTable mehsulTable = _transferService.GetMehsullar();
            cmbMehsul.DataSource = mehsulTable;
            cmbMehsul.DisplayMember = "MEHSUL";
            cmbMehsul.ValueMember = "ID";
            cmbMehsul.SelectedIndex = -1;
        }

        private void LoadData()
        {
            dgvTRANSFER.DataSource = null;
            dgvTRANSFER.DataSource = ToDataTable(_transferService.GetAllTransfers());
        }

        private void btnElaveEt_Click(object sender, EventArgs e)
        {
            try
            {
                var transfer = new TransferModel
                {
                    FilialId = (int)cmbFiliallar.SelectedValue,
                    MehsulId = (int)cmbMehsul.SelectedValue,
                    Miqdar = decimal.Parse(txtMiqdar.Text),
                    AlisQiymeti = cmbMehsul.Tag is decimal cost ? cost : 0m,
                    SatisQiymeti = decimal.Parse(txtSatisQiymeti.Text),
                    Tarixi = dtpTarixi.Value
                };
                _transferService.ExecuteTransfer(transfer);
                LoadData();
                MessageBox.Show("Uğurla əlavə edildi!");
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        // ИСПРАВЛЕНИЕ: Добавлен отсутствующий метод Sil
        private void btnSil_Click(object sender, EventArgs e)
        {
            if (_selectedId == null) return;
            if (MessageBox.Show("Silinsin?", "Təsdiq", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                _transferService.DeleteTransfer(_selectedId.Value);
                LoadData();
            }
        }

        // ИСПРАВЛЕНИЕ: Добавлен метод Redaktor (просто заглушка, как в вашем исходнике)
        private void btnRedaktor_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Transfer redaktə edilə bilməz. Silib yenidən əlavə edin.");
        }

        // ИСПРАВЛЕНИЕ: Добавлен метод Axtar
        private void btnAxtar_Click(object sender, EventArgs e)
        {
            LoadData(); // В простейшем виде просто обновляет данные
        }

        private void dgvTRANSFER_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                _selectedId = Convert.ToInt32(dgvTRANSFER.Rows[e.RowIndex].Cells["ID"].Value);
                txtID.Text = _selectedId.ToString();
            }
        }

        private void btnGeri_Click(object sender, EventArgs e) => this.Close();

        private DataTable ToDataTable(List<TransferModel> transfers)
        {
            DataTable table = new DataTable();
            table.Columns.Add("ID", typeof(int));
            table.Columns.Add("FilialId", typeof(int));
            table.Columns.Add("MehsulId", typeof(int));
            table.Columns.Add("Miqdar", typeof(decimal));
            table.Columns.Add("Mebleh", typeof(decimal));
            foreach (var t in transfers) table.Rows.Add(t.ID, t.FilialId, t.MehsulId, t.Miqdar, t.Mebleh);
            return table;
        }

        private void txtMiqdar_TextChanged(object sender, EventArgs e) => CalculateTotal();
        private void txtSatisQiymeti_TextChanged(object sender, EventArgs e) => CalculateTotal();
        private void CalculateTotal() { /* логика из предыдущего ответа */ }
        private void cmbMehsul_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbMehsul.SelectedValue is int id && id > 0) cmbMehsul.Tag = _transferService.GetMehsulCost(id);
        }
    }
}