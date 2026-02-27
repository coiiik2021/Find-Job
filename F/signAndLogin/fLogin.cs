using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Bunifu.UI.WinForms.BunifuAnimatorNS;


namespace DoAn
{
    public partial class fLogin : Form
    {

        private DAO dao = new DAO();
        public fLogin()
        {
            InitializeComponent();
        }

        private void guna2CirclePictureBox2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        
        

        private void btnClickLogin(object sender, EventArgs e)
        {
            bool isUV = rUngVien.Checked ? true : false;
            if (dao.checkLogin(txtUserName.Text, txtPassword.Text, isUV) == 1 || dao.checkLogin(txtUserName.Text, txtPassword.Text, isUV) == 2)
            {
                fLoading ld = new fLoading(txtUserName.Text, isUV);
                this.Hide();
                ld.Show();
                
            }
            else
            {
                fAnnounce f = new fAnnounce("Account error!!!");
                f.Show();
            }
        }

        private void rUngVien_CheckedChanged(object sender, EventArgs e)
        {

        }
    }
}
