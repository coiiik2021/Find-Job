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
    public partial class UCFrofile : UserControl
    {
        /*informationUV iuv = new informationUV();*/
        string username;
        DAO dao = new DAO();
        UngVien uv = new UngVien();
        imageByte img = new imageByte();
        public UCFrofile(string username)
        {
            this.username = username;
            
            InitializeComponent();
            
            fillInfor();
        }

        public void fillInfor()
        {
            /*iuv = dao.fillInformation(username);*/
            uv = dao.findUngVien(username);
           

            txtEmail.Text = uv.email;
            txtPhone.Text = uv.phone;

            pcUser.Image = img.ConvertStringtoImage(uv.image);
            CandidateCV cv = dao.findCandidateUV(uv.username);


            lblFullName.Text = cv.FullName;
            txtFullName.Text = cv.FullName;
            txtAddress.Text = cv.Address;
            txtCertificate.Text = cv.Certifications;
            txtEducation.Text = cv.Education;
            txtMajor.Text = cv.Major;
            txtEmail.Text = cv.Email;
            txtPhone.Text = cv.Phone;
            dateOfBirth.Text = cv.DateOfBirth.ToString();
            lblExperience.Text = cv.WorkExperience;
            lblGraduationYear.Text = cv.GraduationYear.ToString();
            lblSkill.Text = cv.Skills;


        }

        private void btnChange_Click(object sender, EventArgs e)
        {
            CandidateCV cv = dao.findCandidateUV(username);
            cv.FullName = txtFullName.Text;
            cv.Address = txtAddress.Text;
            cv.Phone = txtPhone.Text;
            cv.DateOfBirth = DateTime.Parse(dateOfBirth.Value.ToString());
            cv.Certifications = txtCertificate.Text;
            cv.Major = txtMajor.Text;
            cv.Education = txtEducation.Text;
            if (dao.chargeCandidateCV(cv))
            {
                fAnnounce f = new fAnnounce("Chage Information Suggest");
                f.Show();
            }
           
        }

        private void txtFullName_TextChanged(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }
    }
}
