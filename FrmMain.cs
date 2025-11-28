using SistemDataSiswa_GaizaBilqis.Forms;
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
    public partial class FrmMain : Form
    {
        private Form activeForm = null;
        private bool _isMenuCollapsed = true;
        private const int WIDTH_COLLAPSED = 70;
        private const int WIDTH_EXPANDED = 201;

        public FrmMain()
        {
            InitializeComponent();
        }

        private void OpenChildForm(Form childForm)
        {
            if (activeForm != null)
                activeForm.Close();

            activeForm = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;

            panel3.Controls.Clear();
            panel3.Controls.Add(childForm);
            panel3.Tag = childForm;
            childForm. BringToFront();
            childForm.Show();
            pageName.Text = childForm.Tag != null ?
                childForm.Tag.ToString().ToUpper() : "Form not found";
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            OpenChildForm(new frmDashboard());
        }

    }
}
