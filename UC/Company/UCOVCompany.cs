using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using DoAn.Model;
namespace DoAn
{
    public partial class UCOVCompany : UserControl
    {
        DAO dao = new DAO();
        bool isUV;
        string username;
        List<JobPositions> listJob = new List<JobPositions>();
        public UCOVCompany(string username, bool isUV)
        {
            this.username = username;
            this.isUV = isUV;
            InitializeComponent();
            
            fillJobHistory();
            
        }

        private void fillJobHistory()
        {
            listJob = dao.listJobOfCompany(username);
            flwJobsNow.Controls.Clear();
            foreach (JobPositions item in listJob)
            {
                UCListJob uc = new UCListJob(item, dao.findCompany(username), isUV, username,false);
                flwJobsNow.Controls.Add(uc);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
           fCreateJob f = new fCreateJob(username);
           this.Hide();
           f.Show();

        }

       

        private void guna2PictureBox1_Click(object sender, EventArgs e)
        {
            fLogin f = new fLogin();
            f.Show();
            this.Hide();
            
           
            
        }

        /*private void btn_update(object sender, EventArgs e)
        {
            fillJobHistory();
        }*/
    }
}
