using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using AMBAR_DINER.Repositories;
using AMBAR_DINER.Models;
using AMBAR_DINER.Data;

namespace AMBAR_DINER.Views
{
    public partial class Hesablar : Form
    {
        private HesablarRepository _repo;
        private int? _selectedId = null;

        public Hesablar()
        {
            InitializeComponent();
            _repo = new HesablarRepository(DbHelper.ConnectionString);
        }

        private void Hesablar_Load(object sender, EventArgs e)
        {
            try
            {
                LoadCombolars();
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Forma yükləyərkən xəta: " + ex.Message);
            }
        }

        private void LoadCombolars()
        {
            try
            {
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
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Filiallar yükləyərkən xəta: " + ex.Message);
            }
        }

        private void LoadData()
        {
            try
            {
                var data = _repo.GetAll();
                dgvHesablar.DataSource = null;
                dgvHesablar.DataSource = data;

                // Настройка заголовков
                if (dgvHesablar.Columns["Id"] != null)
                    dgvHesablar.Columns["Id"].HeaderText = "ID";
                if (dgvHesablar.Columns["FilialId"] != null)
                    dgvHesablar.Columns["FilialId"].HeaderText = "Filial ID";
                if (dgvHesablar.Columns["ToplamBorcu"] != null)
                    dgvHesablar.Columns["ToplamBorcu"].HeaderText = "Toplam Borcu";
                if (dgvHesablar.Columns["Odenilen"] != null)
                    dgvHesablar.Columns["Odenilen"].HeaderText = "Ödənilən";
                if (dgvHesablar.Columns["Qaliq"] != null)
                    dgvHesablar.Columns["Qaliq"].HeaderText = "Qalıq";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Məlumatları yükləyərkən xəta: " + ex.Message);
            }
        }

        private void btnElaveEt_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbFilial.SelectedValue == null)
                {
                    MessageBox.Show("Filial seçin!");
                    return;
                }

                if (!decimal.TryParse(txtToplamBorcu.Text, out decimal toplam) || toplam <= 0)
                {
                    MessageBox.Show("Toplam borcu düzgün daxil edin!");
                    return;
                }

                decimal odenilen = 0;
                if (!string.IsNullOrWhiteSpace(txtOdenilen.Text))
                {
                    if (!decimal.TryParse(txtOdenilen.Text, out odenilen) || odenilen < 0)
                    {
                        MessageBox.Show("Ödənilən məbləğ düzgün daxil edin!");
                        return;
                    }
                }

                var hesab = new AMBAR_DINER.Models.Hesablar
                {
                    FilialId = (int)cmbFilial.SelectedValue,
                    ToplamBorcu = toplam,
                    Odenilen = odenilen,
                    Tarix = dtpTarixi.Value
                };

                _repo.Add(hesab);
                LoadData();
                ClearForm();
                MessageBox.Show("Hesab əlavə edildi!");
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
                if (cmbFilial.SelectedValue == null)
                {
                    MessageBox.Show("Filial seçin!");
                    return;
                }

                if (!decimal.TryParse(txtToplamBorcu.Text, out decimal toplam) || toplam <= 0)
                {
                    MessageBox.Show("Toplam borcu düzgün daxil edin!");
                    return;
                }

                if (!decimal.TryParse(txtOdenilen.Text, out decimal odenilen) || odenilen < 0)
                {
                    MessageBox.Show("Ödənilən məbləğ düzgün daxil edin!");
                    return;
                }

                var hesab = new AMBAR_DINER.Models.Hesablar
                {
                    Id = _selectedId.Value,
                    FilialId = (int)cmbFilial.SelectedValue,
                    ToplamBorcu = toplam,
                    Odenilen = odenilen,
                    Tarix = dtpTarixi.Value
                };

                _repo.Update(hesab);
                LoadData();
                ClearForm();
                MessageBox.Show("Hesab redaktə edildi!");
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
                    MessageBox.Show("Hesab silindi!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Xəta: " + ex.Message);
                }
            }
        }

        private void btnAxtar_Click(object sender, EventArgs e)
        {
            if (cmbFilial.SelectedValue == null)
            {
                LoadData();
                return;
            }

            try
            {
                int filialId = (int)cmbFilial.SelectedValue;
                var allData = _repo.GetAll();
                var filtered = allData.FindAll(x => x.FilialId == filialId);

                dgvHesablar.DataSource = null;
                dgvHesablar.DataSource = filtered;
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

        private void dgvHesablar_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvHesablar.Rows[e.RowIndex];
                _selectedId = (int)row.Cells["Id"].Value;
                txtID.Text = _selectedId.ToString();
                cmbFilial.SelectedValue = (int)row.Cells["FilialId"].Value;
                txtToplamBorcu.Text = row.Cells["ToplamBorcu"].Value.ToString();
                txtOdenilen.Text = row.Cells["Odenilen"].Value.ToString();
                txtQaliq.Text = row.Cells["Qaliq"].Value.ToString();
                if (row.Cells["Tarix"].Value != null)
                    dtpTarixi.Value = (DateTime)row.Cells["Tarix"].Value;
            }
        }

        private void ClearForm()
        {
            _selectedId = null;
            txtID.Clear();
            txtToplamBorcu.Clear();
            txtOdenilen.Clear();
            txtQaliq.Clear();
            cmbFilial.SelectedIndex = -1;
            dtpTarixi.Value = DateTime.Now;
        }
    }
}