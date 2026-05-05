using System;
using System.Windows.Forms;

namespace AMBAR_DINER.Views
{
    public partial class FIRMALAR : Form
    {
        public FIRMALAR()
        {
            InitializeComponent();

            // Настраиваем DataGridView, чтобы он выглядел красиво под твой VIP стиль
            SetupDataGridView();
        }

        private void SetupDataGridView()
        {
            dgvFIRMALAR.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvFIRMALAR.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvFIRMALAR.MultiSelect = false;
        }

        // 1. Кнопка ДОБАВИТЬ (ELAVE ET)
        private void btnElaveEt_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtFirma.Text))
            {
                MessageBox.Show("Lütfən Firma adını daxil edin!", "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            // Здесь будет вызов сохранения
            MessageBox.Show($"{txtFirma.Text} əlavə edilməyə hazırdır.");
        }

        // 2. Кнопка РЕДАКТИРОВАТЬ (REDAKTOR)
        private void btnRedaktor_Click(object sender, EventArgs e)
        {
            if (dgvFIRMALAR.SelectedRows.Count > 0)
            {
                MessageBox.Show("Redaktə rejimi aktivdir.");
            }
            else
            {
                MessageBox.Show("Zəhmət olmasa, cədvəldən bir sətir seçin.");
            }
        }

        // 3. Кнопка УДАЛИТЬ (SIL)
        private void btnSil_Click(object sender, EventArgs e)
        {
            if (dgvFIRMALAR.SelectedRows.Count > 0)
            {
                DialogResult dialog = MessageBox.Show("Silmək istədiyinizə əminsiniz?", "Təsdiq", MessageBoxButtons.YesNo);
                if (dialog == DialogResult.Yes)
                {
                    // Логика удаления
                }
            }
        }

        // 4. Кнопка ПОИСК (AXTAR)
        private void btnAxtar_Click(object sender, EventArgs e)
        {
            string searchName = txtFirma.Text;
            MessageBox.Show($"{searchName} üzrə axtarış edilir...");
        }

        // 5. Кнопка НАЗАД (GERI)
        private void btnGeri_Click(object sender, EventArgs e)
        {
            this.Close(); // Просто закрываем текущую форму
        }

        // Вспомогательный метод для очистки полей
        private void ClearInputs()
        {
            txtID.Clear();
            txtFirma.Clear();
            txtMesulSexs.Clear();
            txtElaqe.Clear();
            txtUnvan.Clear();
            txtVoen.Clear();
        }
    }
}