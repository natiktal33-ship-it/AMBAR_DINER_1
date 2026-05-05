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
            AMBAR vv= new AMBAR();
            vv.Show();            
        }

        private void cyberButton2_Click(object sender, EventArgs e)
        {
            KATEGORIYA vv= new KATEGORIYA();
            vv.Show();
        }

        private void cyberButton3_Click(object sender, EventArgs e)
        {
            ISCI vv= new ISCI();
            vv.Show();
        }

        private void cyberButton4_Click(object sender, EventArgs e)
        {
            FIRMALAR vv= new FIRMALAR();
            vv.Show();
        }

        private void cyberButton9_Click(object sender, EventArgs e)
        {

        }

        private void cyberButton5_Click(object sender, EventArgs e)
        {
            FILIALLAR vv= new FILIALLAR();
            vv.Show();
        }

        private void cyberButton6_Click(object sender, EventArgs e)
        {
            QAZANC vv= new QAZANC();
            vv.Show();
        }

        private void cyberButton7_Click(object sender, EventArgs e)
        {
            XƏRCLƏR vv=new XƏRCLƏR();
            vv.Show();
        }

        private void cyberButton8_Click(object sender, EventArgs e)
        {
         Hesablar vv= new Hesablar();
            vv.Show();
        }
    }
}
