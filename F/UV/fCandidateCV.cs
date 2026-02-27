using DoAn.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DoAn
{
    public partial class fCandidateCV : Form
    {
        UngVien uv = new UngVien();
        imageByte img = new imageByte();
        DAO dao = new DAO();

        public fCandidateCV(UngVien uv)
        {
            this.uv = uv;
            InitializeComponent();
            fill();
        }
        void fill()
        {
            lblUsername.Text = uv.username;
            ptUsername.Image = img.ConvertStringtoImage(uv.image);
            txtEmail.Text = uv.email;
            txtPhone.Text = uv.phone;
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            CandidateCV cv = new CandidateCV(lblUsername.Text, txtFullName.Text, DateTime.Parse(dateOfBirth.Value.ToString()), rMale.Checked, txtEmail.Text, txtPhone.Text, txtAddress.Text, txtPosition.Text, txtSalary.Text, txtEducation.Text, txtMajor.Text, DateTime.Parse(dateGraduationYear.Value.ToString()), cbExperience.Text, txtSkills.Text, cbCertificate.Text); ;
            if (dao.createCandidate(cv))
            {
                fLogin f = new fLogin();
                this.Hide();
                f.Show();
            }
            else
            {
                fAnnounce f = new fAnnounce("Khong the tao");
                this.Show();
            }
        }

        private void guna2CustomGradientPanel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
