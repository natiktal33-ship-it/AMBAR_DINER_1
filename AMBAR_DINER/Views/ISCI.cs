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
    }
}