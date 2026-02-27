using DoAn.Controller;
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
    public partial class UCProfileCT : UserControl
    {
        DAO dao = new DAO();
        informationCompany inforCom = new informationCompany();
        Company company = new Company();
        string username;
        imageByte img = new imageByte();
        public UCProfileCT(string username)
        {
            /*this.username = username;*/
            this.username = username;
            this.company = dao.findCompany(username);
            this.inforCom = dao.fillInforCom(username);
            /*setup();*/
            
            InitializeComponent();
            fillInformation();

        }
        
        void fillInformation()
        {
            pcCompany.Image = img.ConvertStringtoImage(company.image);
            lblNameCompany.Text =company.nameCompany;
            txtFullName.Text = company.nameCompany;
            txtAddress.Text = company.address;
            txtPhone.Text = company.sdt;
            
            txtEmail.Text = company.email;
            txtNamePresident.Text = inforCom.namePresident;
            txtBriefDescription.Text = inforCom.briefDescription;
            txtTaxIdentificationNumber.Text = inforCom.taxIdentificationNumber;
            lblNamePresident.Text = inforCom.namePresident;
            lblBrief_Description.Text = inforCom.briefDescription;

        }

        private void guna2CustomGradientPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnCharge_Click(object sender, EventArgs e)
        {

            company.nameCompany = txtFullName.Text ;
            company.address = txtAddress.Text ;
            company.sdt =  txtPhone.Text;
            company.email = txtEmail.Text;
            inforCom.namePresident = txtNamePresident.Text ;
            inforCom.briefDescription = txtBriefDescription.Text;
            inforCom.taxIdentificationNumber = txtTaxIdentificationNumber.Text;
            if(dao.chargeInforCompany(company, inforCom))
            {
                fAnnounce f = new fAnnounce("charge success");
                f.Show();
            }
            else
            {
                fAnnounce f = new fAnnounce("charge Error");
                f.Show();
            }
        }

        private void txtTaxIdentificationNumber_TextChanged(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void txtBriefDescription_TextChanged(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void txtNamePresident_TextChanged(object sender, EventArgs e)
        {

        }

        private void pcCompany_Click(object sender, EventArgs e)
        {

        }

        private void guna2CustomGradientPanel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void lblNamePresident_Click(object sender, EventArgs e)
        {

        }

        private void lblBrief_Description_Click(object sender, EventArgs e)
        {

        }

        private void lblNameCompany_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void txtPhone_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtEmail_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtAddress_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtFullName_TextChanged(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }
    }
}
