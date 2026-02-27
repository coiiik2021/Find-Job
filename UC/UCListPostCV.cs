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
    public partial class UCListPostCV : UserControl
    {
        PostCV cv;
        DAO dao = new DAO();
        imageByte img = new imageByte();
        bool isUV;
        string username;
        public UCListPostCV(PostCV cv, bool isUV, string username)
        {
            this.cv = cv;
            this.isUV = isUV;
            this.username = username;
            InitializeComponent();
            fill();
        }

        public void fill()
        {
            UngVien uv = dao.findUngVien(cv.username);
            lblAddress.Text = cv.Address;
            lblNameJob.Text = cv.NamePost;
            lblSalary.Text = cv.Salary;
            pcImage.Image = img.ConvertStringtoImage(uv.image);
            if (isUV)
            {
                 btnChoose.Visible = false;
                 rdTym.Visible = false;
            }
            if(dao.CheckFavouriteCV(username, cv.ID))
            {
                rdTym.Checked = true;
            }
        }

        private void btnChoose_Click(object sender, EventArgs e)
        {
            
            fDetailUV f = new fDetailUV(dao.findUngVien(cv.username), username, new JobPositions(), new DateTime());
            
            f.Show();
        }

        private void guna2PictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void lblNameJob_Click(object sender, EventArgs e)
        {

        }

        private void guna2Panel3_Paint(object sender, PaintEventArgs e)
        {

        }


        private void rdTym_CheckedChanged(object sender, EventArgs e)
        {
            dao.addFavouriteCV(username, cv.ID);
        }
    }
}
