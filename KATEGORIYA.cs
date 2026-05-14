using AMBAR_DINER.Repositories;
using System;
using System.Linq;
using System.Windows.Forms;

namespace AMBAR_DINER.Views
{
    public partial class KATEGORIYA : Form
    {
        // Создаем один экземпляр репозитория для всей формы
        private KategoriyaRepository _repo = new KategoriyaRepository();

        public KATEGORIYA()
        {
            InitializeComponent();
            TapsiriqlariYukle(); // Вызываем здесь
        }

        private void TapsiriqlariYukle()
        {
            try
            {
                // Получаем все категории из базы через репозиторий
                var list = _repo.GetAll();

                // Привязываем список к таблице
                dgvKATEGORIYA.DataSource = null; // Сбрасываем старые данные
                dgvKATEGORIYA.DataSource = list;

                // Немного красоты для колонок
                if (dgvKATEGORIYA.Columns["Id"] != null) dgvKATEGORIYA.Columns["Id"].HeaderText = "№";
                if (dgvKATEGORIYA.Columns["KategoriyaAdi"] != null) dgvKATEGORIYA.Columns["KategoriyaAdi"].HeaderText = "Kateqoriya Adı";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Cədvəl yüklənərkən xəta: " + ex.Message);
            }
        }

        // Логика добавления (привязана к кнопке btnElaveEt)
        private void btnElaveEt_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtKATEGORIYA.Text))
                {
                    MessageBox.Show("Zəhmət olmasa kateqoriya adını daxil edin!", "Xəbərdarlıq");
                    return;
                }

                var newKat = new AMBAR_DINER.Models.Kategoriya
                {
                    KategoriyaAdi = txtKATEGORIYA.Text
                };

                _repo.Add(newKat);

                MessageBox.Show("Məlumat uğurla bazaya yazıldı!", "Uğur");
                txtKATEGORIYA.Clear();
                txtKATEGORIYA.Focus();
                // ... твой код добавления ...
               
                TapsiriqlariYukle(); // Обновляем таблицу
                txtKATEGORIYA.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Xəta: " + ex.Message);
            }
        }

        // Кнопка назад (привязана к btnGeri)
        private void btnGeri_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        
            private void btnAxtar_Click(object sender, EventArgs e)
        {
            var text = txtKATEGORIYA.Text.ToLower();
            var fullList = _repo.GetAll();

            // Фильтруем список по введенному тексту
            var filteredList = fullList.Where(x => x.KategoriyaAdi.ToLower().Contains(text)).ToList();

            dgvKATEGORIYA.DataSource = filteredList;
        }

        private void KATEGORIYA_Load(object sender, EventArgs e)
        {

        }

        private void btnRedaktor_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtID.Text))
                {
                    MessageBox.Show("Zəhmət olmasa redaktə etmək üçün bir kateqoriya seçin!", "Xəbərdarlıq");
                    return;
                }

                if (!int.TryParse(txtID.Text, out int id))
                {
                    MessageBox.Show("Kateqoriya ID yanlışdır!", "Xəbərdarlıq");
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtKATEGORIYA.Text))
                {
                    MessageBox.Show("Zəhmət olmasa kateqoriya adını daxil edin!", "Xəbərdarlıq");
                    return;
                }

                var updatedKat = new AMBAR_DINER.Models.Kategoriya
                {
                    Id = id,
                    KategoriyaAdi = txtKATEGORIYA.Text
                };

                _repo.Update(updatedKat);

                MessageBox.Show("Kateqoriya uğurla redaktə edildi!", "Uğur");
                TapsiriqlariYukle();
                txtID.Clear();
                txtKATEGORIYA.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Xəta: " + ex.Message);
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtID.Text))
                {
                    MessageBox.Show("Zəhmət olmasa silmək üçün bir kateqoriya seçin!", "Xəbərdarlıq");
                    return;
                }

                if (!int.TryParse(txtID.Text, out int id))
                {
                    MessageBox.Show("Kateqoriya ID yanlışdır!", "Xəbərdarlıq");
                    return;
                }

                DialogResult result = MessageBox.Show("Bu kateqoriyanı silmək istədiyinizə əminsiniz?", 
                    "Təsdiq", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    _repo.Delete(id);
                    MessageBox.Show("Kateqoriya uğurla silindi!", "Uğur");
                    TapsiriqlariYukle();
                    txtID.Clear();
                    txtKATEGORIYA.Clear();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Xəta: " + ex.Message);
            }
        }

        private void dgvKATEGORIYA_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try   //  трай блок проверки
            {
                txtID.Text = dgvKATEGORIYA.Rows[e.RowIndex].Cells[0].Value.ToString();
                txtKATEGORIYA.Text = dgvKATEGORIYA.Rows[e.RowIndex].Cells[1].Value.ToString();

            }
            catch   //  если проблема с трайдом, не позволит программе упасть
            {

            }
        }
    }
}