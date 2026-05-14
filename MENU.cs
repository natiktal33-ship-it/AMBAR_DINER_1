using AMBAR_DINER.Models;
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
    public partial class MENU : Form
    {
        public MENU()
        {
            InitializeComponent();
        }

        private void cyberButton1_Click(object sender, EventArgs e)
        {
            using (AMBAR form = new AMBAR())
            {
                form.ShowDialog(this);
            }
        }

        private void cyberButton2_Click(object sender, EventArgs e)
        {
            using (KATEGORIYA form = new KATEGORIYA())
            {
                form.ShowDialog(this);
            }
        }

        private void cyberButton3_Click(object sender, EventArgs e)
        {
            using (ISCI form = new ISCI())
            {
                form.ShowDialog(this);
            }
        }

        private void cyberButton4_Click(object sender, EventArgs e)
        {
            using (FIRMALAR form = new FIRMALAR())
            {
                form.ShowDialog(this);
            }
        }

        private void cyberButton9_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cyberButton5_Click(object sender, EventArgs e)
        {
            using (FILIALLAR form = new FILIALLAR())
            {
                form.ShowDialog(this);
            }
        }

        private void cyberButton6_Click(object sender, EventArgs e)
        {
            using (QAZANC form = new QAZANC())
            {
                form.ShowDialog(this);
            }
        }

        private void cyberButton7_Click(object sender, EventArgs e)
        {
            using (XƏRCLƏR form = new XƏRCLƏR())
            {
                form.ShowDialog(this);
            }
        }

        private void cyberButton8_Click(object sender, EventArgs e)
        {
            using (Hesablar form = new Hesablar())
            {
                form.ShowDialog(this);
            }
        }

        private void cyberButton10_Click(object sender, EventArgs e)
        {
            using (TRANSFER form = new TRANSFER())
            {
                form.ShowDialog(this);
            }
        }
    }
}
