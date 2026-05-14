using System;
using System.Windows.Forms;
using AMBAR_DINER.Repositories;
using AMBAR_DINER.Models;

namespace AMBAR_DINER.Views
{
    public partial class FILIALLAR : Form
    {
        // Используем ваш сервер со скриншота
        private string connectionString = @"Server=LAPTOP-N4M801J7\SQLEXPRESS;Database=AMBAR_DINER;Trusted_Connection=True;";
        private FiliallarRepository _repo;

        public FILIALLAR()
        {
            InitializeComponent();
            _repo = new FiliallarRepository(connectionString);
            RefreshGrid();
        }

        private void RefreshGrid()
        {
            dgvFiliallar.DataSource = null;
            dgvFiliallar.DataSource = _repo.GetAll();
        }

        // ELAVE_ET
        private void btnElaveEt_Click(object sender, EventArgs e)
        {
            try
            {
                var newFiliallar = new AMBAR_DINER.Models.Filiallar
                {
                    FilialAdi = txtFilialAdi.Text,
                    Unvan = txtUnvan.Text,
                    Admin = txtAdmin.Text,
                    Nomresi = txtNomresi.Text
                };
                _repo.Add(newFiliallar); // Добавляем новую запись в базу данных
                RefreshGrid();
                ClearInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Xəta baş verdi: " + ex.Message);
            }
        }

        // REDAKTOR
        private void btnRedaktor_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtID.Text)) return;

            _repo.Update(new Filiallar
            {
                Id = int.Parse(txtID.Text),
                FilialAdi = txtFilialAdi.Text,
                Unvan = txtUnvan.Text,
                Admin = txtAdmin.Text,
                Nomresi = txtNomresi.Text
            });
            RefreshGrid();
            ClearInputs();
        }

        // SIL
        private void btnSil_Click(object sender, EventArgs e)
        {
            if (dgvFiliallar.SelectedRows.Count > 0)
            {
                int id = (int)dgvFiliallar.SelectedRows[0].Cells["Id"].Value;
                if (MessageBox.Show("Silmək istəyirsiniz?", "Təsdiq", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    _repo.Delete(id);
                    RefreshGrid();
                }
            }
        }

        // AXTAR
        private void btnAxtar_Click(object sender, EventArgs e)
        {
            dgvFiliallar.DataSource = _repo.Search(txtFilialAdi.Text);
        }

        // Выбор строки из таблицы для редактирования
        private void dgvFiliallar_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvFiliallar.Rows[e.RowIndex];
                txtID.Text = row.Cells["Id"].Value.ToString();
                txtFilialAdi.Text = row.Cells["FilialAdi"].Value.ToString();
                txtUnvan.Text = row.Cells["Unvan"].Value.ToString();
                txtAdmin.Text = row.Cells["Admin"].Value.ToString();
                txtNomresi.Text = row.Cells["Nomresi"].Value.ToString();
            }
        }

        private void btnGeri_Click(object sender, EventArgs e) => this.Close();

        private void ClearInputs()
        {
            txtID.Clear();
            txtFilialAdi.Clear();
            txtUnvan.Clear();
            txtAdmin.Clear();
            txtNomresi.Clear();
        }

        private void FILIALLAR_Load(object sender, EventArgs e)
        {

        }
    }
}
