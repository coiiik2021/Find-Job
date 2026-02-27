using DoAn.Model;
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
    public partial class fPostCV : Form
    {
        string username;
        DAO dao = new DAO();
        public fPostCV(string username)
        {
            this.username = username;
            InitializeComponent();
            this.StartPosition = FormStartPosition.Manual;
            this.Location = new Point(750, 350);
        }

        

        private void fPostCV_Load(object sender, EventArgs e)
        {

        }

        private void btnPostCV_Click(object sender, EventArgs e)
        {
            PostCV cv = new PostCV(0,username, txtNameJob.Text, txtSalary.Text, txtAddress.Text);
            if(dao.postCV(username, cv))
            {
                fAnnounce f = new fAnnounce("Success");
                this.Hide();
                f.Show();

            }
            else
            {
                fAnnounce f = new fAnnounce("ERROR");
                this.Hide();
                f.Show();
            }

        }
    }
}
