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
    public partial class UCSetting : UserControl
    {
        string username;
        bool isUV;
        DAO dao = new DAO();
        public UCSetting(string username, bool isUV)
        {
            this.username=username;
            this.isUV=isUV;
            InitializeComponent();
            
        }

        private void btnChargePass_Click(object sender, EventArgs e)
        {
            fChargePassword f = new fChargePassword(username, isUV);
            f.Show();
        }

        private void guna2Button4_Click(object sender, EventArgs e)
        {
            fChargeImage f = new fChargeImage(username, isUV);
            f.Show();
        }

        private void guna2Button5_Click(object sender, EventArgs e)
        {

            if(isUV)
            {
                if (dao.DeleteTKUV(username))
                {
                    fAnnounce f = new fAnnounce("Delete Account Suggest");
                    f.Show();
                }
            }
            else
            {
                if(dao.deleteTK(username))
                {
                    fAnnounce f = new fAnnounce("Delete Account Suggest");
                    f.Show();
                }
            }
            Task.Delay(1000);
            fLogin f1 = new fLogin();
            f1.Show();
            this.Hide();


        }
    }
}
