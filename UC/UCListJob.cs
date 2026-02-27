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
    public partial class UCListJob : UserControl
    {
        public event EventHandler RequestParentFormClose;
        JobPositions job;
        Company com;
        bool isUV;
        string username;
        DAO dao = new DAO();
        imageByte img = new imageByte();
        bool isListUV;
        public UCListJob(JobPositions job, Company com, bool isUV, string username, bool isListUV)
        {
            this.job = job;
            this.com = com;
            
            this.isUV = isUV;
            this.username = username;
            this.isListUV = isListUV;
            //string _IdJob,string _nameJob, string _nameCompany, string _Salary, string _Address
            InitializeComponent();
            /*rdcheck.Visible = false;*/
            fillImage();
            

            CheckApply();
            if (!isUV)
            {
                btnChoose.Text = "Show";
            }
            
            
            lblNameJob.Text = job.PositionName;
            lblNameCompany.Text = com.nameCompany;
            lblSalary.Text = job.Salary;
            lblAddress.Text = com.address;
            //lblSuccess.Text = "";
            if (isUV)
            {
                
                
                if(dao.checkJobFavourite(username, job.PosittionID))
                {
                    
                    rdTym.Checked = true;
                    
                }

                
            } else
            {
                rdTym.Visible = false;
            }




        }
        public void CloseParentForm()
        {
            OnRequestParentFormClose(EventArgs.Empty);
        }
        protected virtual void OnRequestParentFormClose(EventArgs e)
        {
            RequestParentFormClose?.Invoke(this, e);
        }

        private void fillImage()
        {
            string imgv = dao.GetImage(com.username, false);
            
            if (imgv !="")
            {
                pcCompany.Image = img.ConvertStringtoImage(imgv);
            }
        }

        void CheckApply()
        {
            if (!dao.checkApply(job.PosittionID, username) || !isUV)
            {

                rdoCheckApply.Visible = false;
            }
            
        }


        

        private void guna2Button5_Click(object sender, EventArgs e)
        {
            fDetailCp f = new fDetailCp(job, com, isUV, username);
            f.Show();
        }

        private void ChooseJob(object sender, EventArgs e)
        {
            
            if (isListUV)
            {
                fListUVApply f = new fListUVApply(job); 
                
                f.Show();
            }
            else
            {
                fDetailCp f = new fDetailCp(job, com, isUV, username);
                /*CloseParentForm();*/
                f.Show();
            }

        }

        private void guna2HtmlLabel1_Click(object sender, EventArgs e)
        {

        }

        private void guna2Panel3_Paint(object sender, PaintEventArgs e)
        {
           
        }

        private void guna2PictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void btnTym_Click(object sender, EventArgs e)
        {

        }

        private void rdTym_CheckedChanged(object sender, EventArgs e)
        {
            dao.addJobFavourite(username, job.PosittionID);
        }

        private void rdoCheckApply_CheckedChanged(object sender, EventArgs e)
        {

        }
    }
}
