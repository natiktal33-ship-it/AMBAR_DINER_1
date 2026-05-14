using AMBAR_DINER.Repositories;
using System;
using System.Linq;
using System.Windows.Forms;

namespace AMBAR_DINER.Views
{
    public partial class ISCI : Form
    {
        private IsciRepository _repo = new IsciRepository();

        public ISCI()
        {
            InitializeComponent();
            TapsiriqlariYukle(); // Загружаем список при открытии
        }

        // ОСТАВЛЯЕМ ТОЛЬКО ЭТОТ МЕТОД (с логикой)
        private void TapsiriqlariYukle()
        {
            try
            {
                var data = _repo.GetAll();
                dgvISCI.DataSource = null;
                dgvISCI.DataSource = data;

                // Наводим красоту в заголовках (на азербайджанском)
                if (dgvISCI.Columns["AdiSoyadi"] != null) dgvISCI.Columns["AdiSoyadi"].HeaderText = "Ad Soyad";
                if (dgvISCI.Columns["AldigiMaas"] != null) dgvISCI.Columns["AldigiMaas"].HeaderText = "Maaş";
                if (dgvISCI.Columns["ElaqeNomresi"] != null) dgvISCI.Columns["ElaqeNomresi"].HeaderText = "Telefon";
            }
            catch (Exception ex)
            {
                // Если GetAll еще не готов в репозитории, временно заглушим ошибку
                // MessageBox.Show("Cədvəl yüklənərkən xəta: " + ex.Message);
            }
        }

        private void btnElaveEt_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtAdiSoyadi.Text))
                {
                    MessageBox.Show("Zəhmət olmasa işçinin adını və soyadını daxil edin!", "Xəbərdarlıq");
                    return;
                }

                var newIsci = new AMBAR_DINER.Models.Isci
                {
                    AdiSoyadi = txtAdiSoyadi.Text,
                    DogumTarixi = dtpDogumTarixi.Value,
                    Cins = cmbCins.Text,
                    Unvan = txtUnvan.Text,
                    ElaqeNomresi = txtElaqeNomresi.Text,
                    IsSaatlari = txtIsSaatlari.Text,
                    IsGunleri = txtIsGunleri.Text,
                    AldigiMaas = decimal.TryParse(txtMaas.Text, out decimal m) ? m : 0
                };

                _repo.Add(newIsci);

                MessageBox.Show("İşçi uğurla əlavə edildi!", "Məlumat");

                Temizle();
                TapsiriqlariYukle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Xəta: " + ex.Message);
            }
        }

        private void Temizle()
        {
            txtAdiSoyadi.Clear();
            txtUnvan.Clear();
            txtElaqeNomresi.Clear();
            txtIsSaatlari.Clear();
            txtIsGunleri.Clear();
            txtMaas.Clear();
            cmbCins.SelectedIndex = -1;
        }

        private void btnGeri_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnRedaktor_Click(object sender, EventArgs e)
        {
            if (dgvISCI.CurrentRow == null)
            {
                MessageBox.Show("Cədvəldən bir işçi seçin!");
                return;
            }

            try
            {
                int id = Convert.ToInt32(dgvISCI.CurrentRow.Cells["Id"].Value);
                var updated = new AMBAR_DINER.Models.Isci
                {
                    Id = id,
                    AdiSoyadi = txtAdiSoyadi.Text,
                    DogumTarixi = dtpDogumTarixi.Value,
                    Cins = cmbCins.Text,
                    Unvan = txtUnvan.Text,
                    ElaqeNomresi = txtElaqeNomresi.Text,
                    IsSaatlari = txtIsSaatlari.Text,
                    IsGunleri = txtIsGunleri.Text,
                    AldigiMaas = decimal.TryParse(txtMaas.Text, out decimal m) ? m : 0
                };
                _repo.Update(updated);
                MessageBox.Show("İşçi məlumatları yeniləndi!");
                Temizle();
                TapsiriqlariYukle();
            }
            catch (Exception ex) { MessageBox.Show("Xəta: " + ex.Message); }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (dgvISCI.CurrentRow == null)
            {
                MessageBox.Show("Cədvəldən bir işçi seçin!");
                return;
            }
            if (MessageBox.Show("Bu işçini silmək istəyirsiniz?", "Təsdiq", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    int id = Convert.ToInt32(dgvISCI.CurrentRow.Cells["Id"].Value);
                    _repo.Delete(id);
                    MessageBox.Show("İşçi silindi!");
                    Temizle();
                    TapsiriqlariYukle();
                }
                catch (Exception ex) { MessageBox.Show("Xəta: " + ex.Message); }
            }
        }

        // При клике в таблице — заполняем поля
        private void dgvISCI_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow row = dgvISCI.Rows[e.RowIndex];
            txtAdiSoyadi.Text = row.Cells["AdiSoyadi"].Value?.ToString();
            txtUnvan.Text = row.Cells["Unvan"].Value?.ToString();
            txtElaqeNomresi.Text = row.Cells["ElaqeNomresi"].Value?.ToString();
            txtIsSaatlari.Text = row.Cells["IsSaatlari"].Value?.ToString();
            txtIsGunleri.Text = row.Cells["IsGunleri"].Value?.ToString();
            txtMaas.Text = row.Cells["AldigiMaas"].Value?.ToString();
            cmbCins.Text = row.Cells["Cins"].Value?.ToString();
            if (row.Cells["DogumTarixi"].Value != null)
                dtpDogumTarixi.Value = Convert.ToDateTime(row.Cells["DogumTarixi"].Value);
        }
    } 
}