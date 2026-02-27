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
using static Bunifu.UI.WinForms.BunifuSnackbar;

namespace DoAn
{
    public partial class UCDetailJob : UserControl
    {
        JobPositions job;
        Company com;
        DAO dao = new DAO();
        bool isUV;
        string username;
        imageByte img = new imageByte();
        public UCDetailJob(JobPositions job, Company com, bool isUV, string username)
        {
            
            InitializeComponent();
            this.username = username;
            this.isUV = isUV;
            this.job = job;
            this.com = com;
            
            if(!isUV)
            {
                btnSummit.Text = "DELETE";
                btnSummit.BackColor = Color.Red;
            }
            if (!isUV)
            {
                btnFavourite.Visible = false;
            }
            
            fillImage();
            fillMain();
            fillD();
            
            fillI();
            fillR();

        }

        private void fillImage()
        {
            string imgv = dao.GetImage(com.username, false);
            if (imgv !="")
            {
                pcImageCompany.Image = img.ConvertStringtoImage(imgv);
            }

        }

        private void fillMain()
        {
            lblInformation.Text = job.PositionName + " - Working in " + com.address;  
            lblNameJob.Text = job.PositionName;
            lblNameJob1.Text = job.PositionName;
            lblNameCompany.Text = com.nameCompany;
            lblSalary.Text = job.Salary;
            lblAddress.Text = com.address;
            Time t = new Time();
            lblTGPost.Text = t.thayDoi(job.datePostJob);
            
        }
        private void fillI()
        {

            /*DateSub DATE,
    GenderReq bit,
	DegreeReq varchar(50),
	Career varchar(50),
	rank varchar(50),
	numberOfRecruits int,
    experienceReq varchar(50),
	fromOfWork varchar(50),
    PositionID INT*/
            JobInfor infor = dao.GetInfor(job.PosittionID);
            
            lblI1.Text = infor.Deadline.ToString();
            lblDL.Text = "The deadline for submission : " + lblI1.Text;
            lblI2.Text = infor.Gender ? "Nam" : "Nu";
            lblI6.Text = infor.number + " Employee";
            lblI7.Text = infor.experience;
            lblI8.Text = infor.address;
            
        }

        private void fillR()
        {
            JobDesORReq desrciption = dao.getDesORReq(false, job.PosittionID);

            lblR1.Text = desrciption.txt1;
            lblR2.Text = desrciption.txt2;
            lblR3.Text = desrciption.txt3;
            lblR4.Text = desrciption.txt1;

        }

        private void fillD()
        {
            JobDesORReq desrciption = dao.getDesORReq(true, job.PosittionID);

            lblD1.Text = desrciption.txt1;
            lblD2.Text = desrciption.txt2;
            lblD3.Text = desrciption.txt3;
            lblD4.Text = "Salary: " + job.Salary;
            lblD5.Text = "Address: " + com.address;

        }

        private void btnSummit_Click(object sender, EventArgs e)
        {
            if (!isUV)
            {
                if (dao.deleteJob(job.PosittionID))
                {
                    fAnnounce f = new fAnnounce("Delete Job Suggest");
                    f.Show();
                } else
                {
                    MessageBox.Show("Error delete Job");
                }

            }
            else
            {
                if (dao.checkApply(job.PosittionID, username))
                {
                    fAnnounce f = new fAnnounce("Da apply roi");
                    f.Show();
                } else if (dao.applyJob(job.PosittionID, username))
                {
                    fAnnounce f = new fAnnounce("Apply suggest");
                    f.Show();
                } else 
                {
                    MessageBox.Show("loi");
                }

            }
            
            /*this.Hide();*/

        }

        private void guna2ControlBox3_Click(object sender, EventArgs e)
        {

        }

        private void guna2ControlBox1_Click(object sender, EventArgs e)
        {
            
            this.Hide();



        }

        private void guna2PictureBox4_Click(object sender, EventArgs e)
        {

        }

        private void btnFavourite_Click(object sender, EventArgs e)
        {
            if(dao.addJobFavourite(username, job.PosittionID))
            {
                fAnnounce f = new fAnnounce("add Job suggest");
                /*this.Hide();*/
                f.Show();

            }
            else
            {
                fAnnounce f = new fAnnounce("ERROR add Job");
                /*this.Hide();*/
                f.Show();
            }
        }

        private void guna2Panel2_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
