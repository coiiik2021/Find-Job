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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace DoAn
{
    public partial class fDetailUV : Form
    {
        imageByte img = new imageByte();
        DateTime deadline;
        JobPositions job;
        string usernameCom;
        UngVien uv;
        DAO dao = new DAO();

        public fDetailUV(UngVien uv, string nameCompany, JobPositions job, DateTime deadline)
        {

            this.uv = uv;
            this.usernameCom = nameCompany;
            this.job = job;
            this.deadline = deadline;
            
            InitializeComponent();
            fillInfor();
            fillImage();
            if(nameCompany == " ")
            {
                btnSubmit.Text = "send invite";
            }
        }

        private void fillImage()
        {
            pcImage.Image = img.ConvertStringtoImage(uv.image);
            
        }

        void fillInfor()
        {
            CandidateCV cv = dao.findCandidateUV(uv.username);
            lblName.Text = cv.FullName;
            lblEmail.Text = uv.email;
            lblAddress.Text = cv.Address;
            lblCertificate.Text = cv.Certifications;
            lblEducation.Text = cv.Education;
            lblExperience1.Text = cv.WorkExperience;
            lblMajor.Text = cv.Major;
            lblSDT.Text = uv.phone;
            lblDateOfBirth.Text = cv.DateOfBirth.ToString();
            lblSkill.Text = cv.Skills;
            lblYearEx.Text = cv.GraduationYear.ToString();
        }

        private void pcImage_Click(object sender, EventArgs e)
        {

        }

        private void guna2ControlBox1_Click(object sender, EventArgs e)
        {
            this.Hide();
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            
            if(dao.sendApplyUV(uv.username, dao.findCompany(usernameCom), job, deadline))
            {
                fAnnounce f = new fAnnounce("Đã gửi apply");
                f.Show();
            } else
            {
                fAnnounce f = new fAnnounce("Error");
                f.Show();
            }
        }

        private void lblSDT_Click(object sender, EventArgs e)
        {

        }

        private void lblAddress_Click(object sender, EventArgs e)
        {

        }

        private void guna2PictureBox7_Click(object sender, EventArgs e)
        {

        }

        private void guna2Panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lblYearEx_Click(object sender, EventArgs e)
        {

        }

        private void guna2PictureBox10_Click(object sender, EventArgs e)
        {

        }

        private void btnOpp_Click(object sender, EventArgs e)
        {
            FOppoint fopp = new FOppoint(usernameCom, uv.username, true);
            
            fopp.Show();
        }
    }
}
