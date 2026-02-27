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
    public partial class UCListUV : UserControl
    {
        imageByte img = new imageByte();
        DateTime deadline;
        JobPositions job;
        string username;
        DAO dao = new DAO();
        UngVien uv;
        public UCListUV(UngVien uv, string username,JobPositions job, DateTime deadline)
        {
           
            this.uv = uv;   
            this.username = username;
            this.job = job;
            this.deadline = deadline;
            InitializeComponent();
            /*informationUV inforUV = dao.fillInformation(uv.username);*/
            fillImage();
            /*lblFullName.Text = inforUV.fullName;*/
            lblSDT.Text = uv.phone;
            lblEmail.Text = uv.email;
            lblFullName.Text = dao.findCandidateUV(uv.username).FullName;
        }

        private void fillImage()
        {
            pcImage.Image = img.ConvertStringtoImage(uv.image);
            /*string imgv = dao.GetImage(uv.username, true);
            MessageBox.Show(uv.image);*/
            /*if (imgv !="")
            {
               
            }*/
        }


        private void btnChoose_Click(object sender, EventArgs e)
        {

            fDetailUV f = new fDetailUV(uv, username, job, deadline);
            f.Show();

        }

        private void guna2Panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void rdoSubmmit_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void lblEmail_Click(object sender, EventArgs e)
        {

        }

        private void lblSubmit_Click(object sender, EventArgs e)
        {

        }
    }
}
