using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DoAn
{
    public partial class fStart : Form
    {
        public fStart()
        {
            InitializeComponent();
        }

        private void guna2Shapes1_Click(object sender, EventArgs e)
        {

        }

        private void guna2CirclePictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void guna2Panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            fLogin lg = new fLogin();
            this.Hide();
            lg.ShowDialog();
            
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            fSignUpNV f = new fSignUpNV();
            this.Hide();
            f.ShowDialog();
            
        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            fSignUpNTD f = new fSignUpNTD();
            this.Hide();
            f.ShowDialog();
            
        }
    }
}
