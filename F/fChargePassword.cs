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
    public partial class fChargePassword : Form
    {
        string username;
        bool isUV;
        DAO dao = new DAO();
        public fChargePassword(string username, bool isUV)
        {
            this.username = username;
            this.isUV = isUV;
            InitializeComponent();
            
        }


        private void btnChangePass_Click(object sender, EventArgs e)
        {
            if(dao.checkLogin(username, txtPasswordNow.Text, isUV) != 0)
            {
                if (txtPasswordNew1.Text.Equals(txtPasswordNew2.Text))
                {
                    dao.ChargePassword(username, txtPasswordNew1.Text, isUV);
                    fAnnounce f = new fAnnounce("Charge Password Suggest");
                    this.Hide();
                    f.Show();
                }
                else
                {
                    MessageBox.Show("2 MK sai", "Thông báo",
                                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtPasswordNew1.Focus();
                }
            }
            else
            {
                MessageBox.Show("Password ERROR", "Thông báo",
                                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPasswordNow.Focus();
            }
        }
    }
}
