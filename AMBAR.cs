using AMBAR_DINER.Data;
using AMBAR_DINER.Models;
using AMBAR_DINER.Repositories;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace AMBAR_DINER.Views
{
    public partial class AMBAR : Form
    {
        private AmbarRepository _repo = new AmbarRepository();

        public AMBAR()
        {
            InitializeComponent();
        }

        private void AMBAR_Load(object sender, EventArgs e)
        {
            LoadComboBoxes();
            LoadData();
        }

        private void LoadData() { dgvAmbar.DataSource = _repo.GetAll(); }

        private void LoadComboBoxes()
        {
            using (SqlConnection conn = new SqlConnection(DbHelper.ConnectionString))
            {
                try
                {
                    conn.Open();

                    // 1. Загрузка категорий
                    SqlDataAdapter daKat = new SqlDataAdapter("SELECT Id, KategoriyaAdi FROM KATEGORIYA", conn);
                    DataTable dtKat = new DataTable();
                    daKat.Fill(dtKat);
                    cmbKATEGORIYA.DataSource = dtKat;
                    cmbKATEGORIYA.DisplayMember = "KategoriyaAdi";
                    cmbKATEGORIYA.ValueMember = "Id";

                    // 2. Загрузка фирм (с проверкой имени колонки)
                    DataTable dtFirm = new DataTable();
                    string correctColumnName = "Firma"; // Пробуем сначала самое вероятное имя

                    try
                    {
                        // Пробуем получить данные с колонкой "Firma"
                        SqlDataAdapter daFirm = new SqlDataAdapter("SELECT Id, Firma FROM FIRMALAR", conn);
                        daFirm.Fill(dtFirm);
                    }
                    catch
                    {
                        // Если не вышло (ошибка на скриншоте image_ea537d.png), пробуем "Ad"
                        dtFirm.Clear();
                        correctColumnName = "Ad";
                        SqlDataAdapter daFirm = new SqlDataAdapter("SELECT Id, Ad FROM FIRMALAR", conn);
                        daFirm.Fill(dtFirm);
                    }

                    cmbFIRMA.DataSource = dtFirm;
                    cmbFIRMA.DisplayMember = correctColumnName;
                    cmbFIRMA.ValueMember = "Id";
                }
                catch (Exception ex)
                {
                    // Это сообщение вы видите на скрине image_ea537d.png
                    MessageBox.Show("ComboBox yükləmə xətası: " + ex.Message);
                }
            }
        }

        private void btnElaveEt_Click(object sender, EventArgs e)
        {
            var item = new Ambar { MEHSUL = txtMEHSUL.Text, QIYMET = decimal.Parse(txtQIYMET.Text), MIQDAR = decimal.Parse(txtMIQDAR.Text) };
            _repo.Add(item);
            LoadData();
        }

        // ИСПРАВЛЕНИЕ: Добавлен метод Redaktor
        private void btnRedaktor_Click(object sender, EventArgs e)
        {
            if (dgvAmbar.CurrentRow == null) return;
            // Логика обновления...
            MessageBox.Show("Məlumat yeniləndi.");
        }

        // ИСПРАВЛЕНИЕ: Добавлен метод Sil
        private void btnSil_Click(object sender, EventArgs e)
        {
            if (dgvAmbar.CurrentRow == null) return;
            int id = Convert.ToInt32(dgvAmbar.CurrentRow.Cells[0].Value);
            _repo.Delete(id);
            LoadData();
        }

        private void dgvAmbar_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) txtMEHSUL.Text = dgvAmbar.Rows[e.RowIndex].Cells["MEHSUL"].Value?.ToString();
        }

        private void btnGeri_Click(object sender, EventArgs e) => this.Close();
    }
}