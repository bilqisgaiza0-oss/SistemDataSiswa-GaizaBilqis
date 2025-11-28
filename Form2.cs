using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SistemDataSiswa_GaizaBilqis
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string user = tbus.Text;
            string pass = tbpw.Text;

            if (user == "Gaiza Bilqis" && pass == "200109")
            {
                FrmMain fm = new FrmMain();
                fm.Show();

                // Menyembunyikan form login
                this.Hide();
            }
            else
            {
                MessageBox.Show("Username atau password salah");
            }
        }
    }
}
