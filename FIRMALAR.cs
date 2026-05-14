using System;
using System.Windows.Forms;
using AMBAR_DINER.Models;
using AMBAR_DINER.Repositories;

namespace AMBAR_DINER.Views
{
    public partial class FIRMALAR : Form
    {
        private readonly FirmalarRepository _repository;
        private string connString = @"Server=LAPTOP-N4M801J7\SQLEXPRESS;Database=AMBAR_DINER;Trusted_Connection=True;";

        public FIRMALAR()
        {
            InitializeComponent();
            _repository = new FirmalarRepository(connString);
            RefreshData();
        }

        private void RefreshData() { dgvFIRMALAR.DataSource = _repository.GetAll(); }

        private void btnElaveEt_Click(object sender, EventArgs e)
        {
            var f = new Firmalar { FirmaAdi = txtFirma.Text, MesulSexs = txtMesulSexs.Text, Elaqe = txtElaqe.Text };
            _repository.Add(f);
            RefreshData();
        }

        // ИСПРАВЛЕНИЕ: Добавлен метод Redaktor
        private void btnRedaktor_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Redaktə funksiyası hələ aktiv deyil.");
        }

        // ИСПРАВЛЕНИЕ: Добавлен метод Axtar
        private void btnAxtar_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtFirma.Text))
                dgvFIRMALAR.DataSource = _repository.Search(txtFirma.Text);
            else
                RefreshData();
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (dgvFIRMALAR.CurrentRow == null) return;
            int id = Convert.ToInt32(dgvFIRMALAR.CurrentRow.Cells["Id"].Value);
            _repository.Delete(id);
            RefreshData();
        }

        private void dgvFIRMALAR_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var r = dgvFIRMALAR.Rows[e.RowIndex];
                txtID.Text = r.Cells["Id"].Value?.ToString();
                txtFirma.Text = r.Cells["FirmaAdi"].Value?.ToString();
            }
        }

        private void btnGeri_Click(object sender, EventArgs e) => this.Close();
    }
}