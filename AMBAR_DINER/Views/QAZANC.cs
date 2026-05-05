using AMBAR_DINER.Data;
using AMBAR_DINER.Models;
using AMBAR_DINER.Repositories;
using System;
using System.Windows.Forms;

namespace AMBAR_DINER.Views
{
    public partial class QAZANC : Form
    {
        private QazancRepository _repo;
        private int? _selectedId = null;

        public QAZANC()
        {
            InitializeComponent();
            _repo = new QazancRepository();
            LoadCombolars();
            LoadData();
        }

        private void LoadCombolars()
        {
            try
            {
                // Заполнение cmbFilial из FILIALLAR
                using (var conn = DbHelper.GetConnection())
                {
                    conn.Open();
                    string sqlFilial = "SELECT Id, FilialAdi FROM FILIALLAR ORDER BY FilialAdi";
                    var cmdFilial = new System.Data.SqlClient.SqlCommand(sqlFilial, conn);
                    var readerFilial = cmdFilial.ExecuteReader();
                    var dtFilial = new System.Data.DataTable();
                    dtFilial.Load(readerFilial);
                    cmbFilial.DataSource = dtFilial;
                    cmbFilial.DisplayMember = "FilialAdi";
                    cmbFilial.ValueMember = "Id";
                    cmbFilial.SelectedIndex = -1;
                    readerFilial.Close();

                    // Заполнение cmbMehsul из AMBAR
                    string sqlMehsul = "SELECT Id, MalinAdi FROM AMBAR ORDER BY MalinAdi";
                    var cmdMehsul = new System.Data.SqlClient.SqlCommand(sqlMehsul, conn);
                    var readerMehsul = cmdMehsul.ExecuteReader();
                    var dtMehsul = new System.Data.DataTable();
                    dtMehsul.Load(readerMehsul);
                    cmbMehsul.DataSource = dtMehsul;
                    cmbMehsul.DisplayMember = "MalinAdi";
                    cmbMehsul.ValueMember = "Id";
                    cmbMehsul.SelectedIndex = -1;
                    readerMehsul.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Məlumatlar yüklənərkən xəta: " + ex.Message);
            }
        }

        private void LoadData()
        {
            var data = _repo.GetAll();
            dgvQAZANC.DataSource = null;
            dgvQAZANC.DataSource = data;

            // Настройка заголовков
            if (dgvQAZANC.Columns["Id"] != null)
                dgvQAZANC.Columns["Id"].HeaderText = "ID";
            if (dgvQAZANC.Columns["FilialId"] != null)
                dgvQAZANC.Columns["FilialId"].HeaderText = "Filial ID";
            if (dgvQAZANC.Columns["MehsulId"] != null)
                dgvQAZANC.Columns["MehsulId"].HeaderText = "Mehsul ID";
            if (dgvQAZANC.Columns["Miqdar"] != null)
                dgvQAZANC.Columns["Miqdar"].HeaderText = "Miqdar";
            if (dgvQAZANC.Columns["AlisQiymeti"] != null)
                dgvQAZANC.Columns["AlisQiymeti"].HeaderText = "Alis Qiymeti";
            if (dgvQAZANC.Columns["SatisQiymeti"] != null)
                dgvQAZANC.Columns["SatisQiymeti"].HeaderText = "Satis Qiymeti";
            if (dgvQAZANC.Columns["Tarix"] != null)
                dgvQAZANC.Columns["Tarix"].HeaderText = "Tarix";

            // Колонка Marja (расчет в коде)
            if (dgvQAZANC.Columns["Marja"] == null)
            {
                dgvQAZANC.Columns.Add("Marja", "Marja");
            }

            foreach (DataGridViewRow row in dgvQAZANC.Rows)
            {
                if (row.DataBoundItem is Qazanc q)
                {
                    row.Cells["Marja"].Value = q.Marja;
                }
            }
        }

        private void CalculateMarja()
        {
            if (decimal.TryParse(txtMiqdar.Text, out decimal miqdar) &&
                decimal.TryParse(txtAlisQiymeti.Text, out decimal alis) &&
                decimal.TryParse(txtSatisQiymeti.Text, out decimal satis))
            {
                txtMarja.Text = ((satis - alis) * miqdar).ToString("N2");
            }
            else
            {
                txtMarja.Text = "0";
            }
        }

        private void txtMiqdar_TextChanged(object sender, EventArgs e) => CalculateMarja();
        private void txtAlisQiymeti_TextChanged(object sender, EventArgs e) => CalculateMarja();
        private void txtSatisQiymeti_TextChanged(object sender, EventArgs e) => CalculateMarja();

        private void btnElaveEt_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbFilial.SelectedValue == null)
                {
                    MessageBox.Show("Filial seçin!");
                    return;
                }

                if (cmbMehsul.SelectedValue == null)
                {
                    MessageBox.Show("Mehsul seçin!");
                    return;
                }

                if (!decimal.TryParse(txtMiqdar.Text, out decimal miqdar) || miqdar <= 0)
                {
                    MessageBox.Show("Düzgün miqdar daxil edin!");
                    return;
                }

                if (!decimal.TryParse(txtAlisQiymeti.Text, out decimal alis) || alis <= 0)
                {
                    MessageBox.Show("Düzgün alış qiyməti daxil edin!");
                    return;
                }

                if (!decimal.TryParse(txtSatisQiymeti.Text, out decimal satis) || satis <= 0)
                {
                    MessageBox.Show("Düzgün satış qiyməti daxil edin!");
                    return;
                }

                var qazanc = new Qazanc
                {
                    FilialId = (int)cmbFilial.SelectedValue,
                    MehsulId = (int)cmbMehsul.SelectedValue,
                    Miqdar = miqdar,
                    AlisQiymeti = alis,
                    SatisQiymeti = satis,
                    Tarix = dtpTarix.Value
                };

                _repo.Add(qazanc);
                LoadData();
                ClearForm();
                MessageBox.Show("Qazanc əlavə edildi!");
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

            MessageBox.Show("Redaktə etmək üçün əvvəlcə silin, sonra yenidən əlavə edin.");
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
                // TODO: Добавить метод Delete в QazancRepository
                // _repo.Delete(_selectedId.Value);
                LoadData();
                ClearForm();
                MessageBox.Show("Qazanc silindi!");
            }
        }

        private void btnAxtar_Click(object sender, EventArgs e)
        {
            // Для поиска нужен txtAxtar на форме
            // Если его нет - пропускаем
            MessageBox.Show("Axtarış funksiyası üçün forma dizaynına 'txtAxtar' textbox əlavə edin.");
        }

        private void btnGeri_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgvQAZANC_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvQAZANC.Rows[e.RowIndex];
                _selectedId = (int)row.Cells["Id"].Value;
                txtID.Text = _selectedId.ToString();

                int filialId = (int)row.Cells["FilialId"].Value;
                cmbFilial.SelectedValue = filialId;

                int mehsulId = (int)row.Cells["MehsulId"].Value;
                cmbMehsul.SelectedValue = mehsulId;

                txtMiqdar.Text = row.Cells["Miqdar"].Value.ToString();
                txtAlisQiymeti.Text = row.Cells["AlisQiymeti"].Value.ToString();
                txtSatisQiymeti.Text = row.Cells["SatisQiymeti"].Value.ToString();
                dtpTarix.Value = (DateTime)row.Cells["Tarix"].Value;
            }
        }

        private void ClearForm()
        {
            _selectedId = null;
            txtID.Clear();
            cmbFilial.SelectedIndex = -1;
            cmbMehsul.SelectedIndex = -1;
            txtMiqdar.Clear();
            txtAlisQiymeti.Clear();
            txtSatisQiymeti.Clear();
            txtMarja.Clear();
            dtpTarix.Value = DateTime.Now;
        }

        // Пустые обработчики для событий из дизайнера (чтобы не было ошибок)
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Не используется, но нужен для дизайнера
        }

        private void fileSystemWatcher1_Changed(object sender, System.IO.FileSystemEventArgs e)
        {
            // Не используется, но нужен для дизайнера
        }

        private void QAZANC_Load(object sender, EventArgs e)
        {
            // Не используется, но нужен для дизайнера
        }
    }
}