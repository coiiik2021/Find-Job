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
    public partial class fCreateJob : Form
    {
        DAO dao = new DAO();

        string username;

        public fCreateJob(string username)
        {
            InitializeComponent();
            this.username = username;

            
        }

       

        private void guna2TextBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void guna2ComboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }


        private void guna2Button1_Click(object sender, EventArgs e)
        {
            JobPositions jobPositions = new JobPositions(0, username, txtNameJob.Text, txtSalary.Text, DateTime.Now);
            
            JobInfor jobInfor = new JobInfor(rMale.Checked, int.Parse(txtNumber.Text), cbCertificate.Text, txtAddress.Text, cbExperience.Text , DateTime.Parse(dateDeadline.Value.ToString()));

            JobDesORReq req = new JobDesORReq(txtReq1.Text, txtReq2.Text, txtReq3.Text);
            JobDesORReq des = new JobDesORReq(txtDes1.Text, txtDes2.Text, txtDes3.Text);

            if (dao.PostJob(jobPositions, jobInfor, req, des))
            {
                fAnnounce fA = new fAnnounce("ACCESS");
                fA.Show();
            }
            else
            {
                fAnnounce f1 = new fAnnounce("Loi");
                f1.Show();
            }
            
            
            
        }

        private void guna2TextBox8_TextChanged(object sender, EventArgs e)
        {

        }

        private void rFemale_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void rMale_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void label15_Click(object sender, EventArgs e)
        {

        }

        private void txtNumber_TextChanged(object sender, EventArgs e)
        {

        }

        private void label14_Click(object sender, EventArgs e)
        {

        }

        private void label12_Click(object sender, EventArgs e)
        {

        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void txtDes3_TextChanged(object sender, EventArgs e)
        {

        }

        private void label13_Click(object sender, EventArgs e)
        {

        }

        private void txtDes1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void txtReq3_TextChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void txtReq2_TextChanged(object sender, EventArgs e)
        {

        }

        private void dateDeadline_ValueChanged(object sender, EventArgs e)
        {

        }

        private void cbExperience_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void guna2CustomGradientPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void txtre1_Click(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void txtSalary_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtReq1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
