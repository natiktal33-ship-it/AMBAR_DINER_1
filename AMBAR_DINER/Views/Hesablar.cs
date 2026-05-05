using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AMBAR_DINER.Views
{
    public partial class Hesablar : Form
    {
        // Класс данных переименован в HesablarData (или можно HesablarInfo)
        public class HesablarData
        {
            public int Id { get; set; }
            public int FilialId { get; set; }
            public decimal ToplamBorcu { get; set; }
            public decimal Odenilen { get; set; }

            // Расчет остатка
            public decimal Qaliq => ToplamBorcu - Odenilen;
        }

        public Hesablar()
        {
            InitializeComponent();
        }

        private void Hesablar_Load(object sender, EventArgs e)
        {
            // Код загрузки формы
        }

        private void btnElaveEt_Click(object sender, EventArgs e)
        {
            // Код добавления записи
        }

        private void btnRedaktor_Click(object sender, EventArgs e)
        {
            // Код редактирования
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            // Код удаления
        }

        private void btnAxtar_Click(object sender, EventArgs e)
        {
            // Код поиска
        }

        private void btnGeri_Click(object sender, EventArgs e)
        {
            // Код возврата/закрытия
            this.Close();
        }
    }
}