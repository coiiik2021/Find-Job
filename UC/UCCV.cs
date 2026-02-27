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
    public partial class UCCV : UserControl
    {
        string username;
        DAO dao = new DAO();
        bool isUV;
        public UCCV(string username, bool isUV)
        {
            this.isUV = isUV;
            this.username = username;   
            InitializeComponent();
            fillCV();
            setupSalary();
            if (!isUV)
            {
                btnPostCV.Visible = false;
            }
        }
        private void setupSalary()
        {
            tbSalary.Maximum = 20;
            tbSalary.Minimum = 3;
            tbSalary.Value = 3;

        }

        public void fillCV()
        {
            flwListCV.Controls.Clear();
            List<PostCV> list = dao.fullCV(username, isUV);
            
            foreach (PostCV post in list)
            {
                
                
                if ((!isUV && (tbSalary.Value >= post.getSalary() || tbSalary.Value == 3)
                    && (cbNameJob.Text == "" || cbNameJob.Text.IndexOf(post.NamePost, StringComparison.OrdinalIgnoreCase) != -1)
                     && (cbAddress.Text == "" || post.Address.IndexOf(cbAddress.Text, StringComparison.OrdinalIgnoreCase) != -1)) || isUV
                    )
                {
                    UCListPostCV uc = new UCListPostCV(post, isUV, username);
                    uc.Width = flwListCV.Width/2 - 10;
                    flwListCV.Controls.Add(uc);
                }
            }
        }

        private void btnPostCV_Click(object sender, EventArgs e)
        {
            fPostCV f = new fPostCV(username);
            f.Show();
            fillCV();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            fillCV();
        }

        private void lblOffSalary_Click(object sender, EventArgs e)
        {

        }

        private void tbSalary_Scroll(object sender, ScrollEventArgs e)
        {
            lblOffSalary.Text = tbSalary.Value.ToString() + " Triệu Đồng";
        }

        private void UCCV_Load(object sender, EventArgs e)
        {

        }
    }
}
