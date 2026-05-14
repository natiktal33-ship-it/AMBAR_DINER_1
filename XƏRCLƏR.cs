using AMBAR_DINER.Data;
using AMBAR_DINER.Models;
using AMBAR_DINER.Repositories;
using System;
using System.Windows.Forms;


namespace AMBAR_DINER.Views
{
    public partial class XƏRCLƏR : Form
    {
        private XerclerRepository _repo;
        private int? _selectedId = null;

        public XƏRCLƏR()
        {
            InitializeComponent();
            _repo = new XerclerRepository(DbHelper.ConnectionString);
            LoadData();
        }

        private void LoadData()
        {
            dgvXƏRCLƏR.DataSource = null;
            dgvXƏRCLƏR.DataSource = _repo.GetAll();

            // Настройка заголовков
            if (dgvXƏRCLƏR.Columns["Id"] != null)
                dgvXƏRCLƏR.Columns["Id"].HeaderText = "ID";
            if (dgvXƏRCLƏR.Columns["XercAdi"] != null)
                dgvXƏRCLƏR.Columns["XercAdi"].HeaderText = "Xərc Adı";
            if (dgvXƏRCLƏR.Columns["Summa"] != null)
                dgvXƏRCLƏR.Columns["Summa"].HeaderText = "Məbləğ";
            if (dgvXƏRCLƏR.Columns["Tarix"] != null)
                dgvXƏRCLƏR.Columns["Tarix"].HeaderText = "Tarix";
            if (dgvXƏRCLƏR.Columns["Qeyd"] != null)
                dgvXƏRCLƏR.Columns["Qeyd"].HeaderText = "Qeyd";
        }

        private void btnElaveEt_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtXercAdi.Text))
                {
                    MessageBox.Show("Xərc adını daxil edin!");
                    return;
                }

                if (!decimal.TryParse(txtSumma.Text, out decimal summa) || summa <= 0)
                {
                    MessageBox.Show("Düzgün məbləğ daxil edin!");
                    return;
                }

                var xerc = new Xercler
                {
                    XercAdi = txtXercAdi.Text,
                    Summa = summa,
                    Tarix = dtpTarix.Value,
                    Qeyd = txtQeyd.Text
                };

                _repo.Add(xerc);
                LoadData();
                ClearForm();
                MessageBox.Show("Xərc əlavə edildi!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Xəta: " + ex.Message);
            }
        }

        private void btnRedaktor_Click(object sender, EventArgs e)
        {
            if (!_selectedId.HasValue)
            {
                MessageBox.Show("Zəhmət olmasa, cədvəldən bir sətir seçin!");
                return;
            }

            try
            {
                if (!decimal.TryParse(txtSumma.Text, out decimal summa) || summa <= 0)
                {
                    MessageBox.Show("Düzgün məbləğ daxil edin!");
                    return;
                }

                var xerc = new Xercler
                {
                    Id = _selectedId.Value,
                    XercAdi = txtXercAdi.Text,
                    Summa = summa,
                    Tarix = dtpTarix.Value,
                    Qeyd = txtQeyd.Text
                };

                _repo.Update(xerc);
                LoadData();
                ClearForm();
                MessageBox.Show("Xərc redaktə edildi!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Xəta: " + ex.Message);
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (!_selectedId.HasValue)
            {
                MessageBox.Show("Zəhmət olmasa, cədvəldən bir sətir seçin!");
                return;
            }

            if (MessageBox.Show("Silmək istəyirsiniz?", "Təsdiq", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    _repo.Delete(_selectedId.Value);
                    LoadData();
                    ClearForm();
                    MessageBox.Show("Xərc silindi!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Xəta: " + ex.Message);
                }
            }
        }

        private void btnAxtar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtXercAdi.Text))
            {
                LoadData();
                return;
            }

            try
            {
                var allData = _repo.GetAll();
                var filtered = allData.FindAll(x => x.XercAdi.ToLower().Contains(txtXercAdi.Text.ToLower()));

                dgvXƏRCLƏR.DataSource = null;
                dgvXƏRCLƏR.DataSource = filtered;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Axtarış xətası: " + ex.Message);
            }
        }

        private void btnGeri_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgvXƏRCLƏR_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvXƏRCLƏR.Rows[e.RowIndex];
                _selectedId = (int)row.Cells["Id"].Value;
                txtID.Text = _selectedId.ToString();
                txtXercAdi.Text = row.Cells["XercAdi"].Value.ToString();
                txtSumma.Text = row.Cells["Summa"].Value.ToString();
                dtpTarix.Value = (DateTime)row.Cells["Tarix"].Value;
                txtQeyd.Text = row.Cells["Qeyd"].Value?.ToString();
            }
        }

        private void ClearForm()
        {
            _selectedId = null;
            txtID.Clear();
            txtXercAdi.Clear();
            txtSumma.Clear();
            dtpTarix.Value = DateTime.Now;
            txtQeyd.Clear();
        }

        private void XƏRCLƏR_Load(object sender, EventArgs e)
        {

        }
    }
}
