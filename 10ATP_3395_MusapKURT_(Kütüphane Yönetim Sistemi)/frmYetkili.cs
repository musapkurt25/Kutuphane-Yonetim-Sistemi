using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.OleDb;

namespace _10ATP_3395_MusapKURT__Kütüphane_Yönetim_Sistemi_
{
    public partial class frmYetkili : Form
    {
        public frmYetkili()
        {
            InitializeComponent();
        }

        private void frmYetkili_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;

        }

        private void button1_Click(object sender, EventArgs e)
        {
            frmKitap frm = new frmKitap();
            frm.ShowDialog();
        }

        private void btnCikis_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void frmMusteri_Click(object sender, EventArgs e)
        {
            
        }

        private void frmYetkili_FormClosed(object sender, FormClosedEventArgs e)
        {
            this.Hide();
            frmGiris frmG = new frmGiris();
            frmG.ShowDialog();
        }

        private void btnKitap_Click(object sender, EventArgs e)
        {
            FormAc(new frmKitap());
        }

        private void btnCikıs_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        // Formları panel içerisinde açmak için kullanılır.
        void FormAc(Form frm)
        {
            panelIcerik.Controls.Clear();

            frm.TopLevel = false;

            frm.FormBorderStyle =
                FormBorderStyle.None;

            frm.Dock = DockStyle.Fill;

            panelIcerik.Controls.Add(frm);

            frm.Show();
        }

        private void btnMusteri_Click(object sender, EventArgs e)
        {
            FormAc(new frmZiyaretçiler());
        }

        private void btnEmanet_Click(object sender, EventArgs e)
        {
            FormAc(new frmEmanet());
        }

        private void panelMain_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panelIcerik_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
