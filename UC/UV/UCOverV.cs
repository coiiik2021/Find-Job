
using DoAn.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace DoAn
{
    public partial class UCOverV : UserControl
    {

        DAO dao = new DAO();
        List<JobPositions> listJob = new List<JobPositions>();
        
        bool isUV;
        string username;
        int option;
        public UCOverV(bool isUV, string username, bool over)
        {
            this.isUV = isUV;
            this.username = username;
            this.option = over ? 1: 0;
           
            InitializeComponent();
            titleListJob();
            /*flwJobsNow.Controls.Clear();*/
            
            
            populateListJob();
            setupSalary();

        }

       

        public void titleListJob()
        {
            if(option == 2) {
                lblTitleListJob.Text = "Job favourite";
                return;
            }
            if(cbAddress.Text == "" && cbNameJob.Text == "" && txtSearchJob.Text == "" && tbSalary.Value == 3)
            {
                lblTitleListJob.Text = "Jobs Now";
            } else if(option == 0 || !isUV)
            {
                lblTitleListJob.Text = "History";
            } else
            {
                lblTitleListJob.Text = "Jobs Search";
            }
        }


        private void setupSalary()
        {
            tbSalary.Maximum = 20;
            tbSalary.Minimum = 3;
            tbSalary.Value = 3;
            
        }

        private void guna2VScrollBar1_Scroll(object sender, ScrollEventArgs e)
        {

        }

        private void ucListJob1_Load(object sender, EventArgs e)
        {
            flwJobsNow.Controls.Clear();
            titleListJob();
            populateListJob();
            
        }
        

        private void guna2ComboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }


        private void populateListJob()
        {
            if (!isUV || option == 1)
            {
                btnJobFavourite.Visible = false;
            }
            flwJobsNow.Controls.Clear();
            titleListJob();

            switch (option)
            {
                
                case 1:
                    listJob =  isUV ? dao.fillAllJob() : dao.listJobOfCompany(username);
                    break;
                case 0:
                    listJob = isUV ? dao.fillHistoryApply(username) : dao.listJobOfCompany(username);
                    break;
                default:
                    listJob = dao.fillJobFavourite(username);
                    break;

            }
            /*if (option == 2)
            {
                listJob = dao.fillJobFavourite(username);
            } 
            else listJob = (option == 1 && isUV) ? dao.fillAllJob() : dao.listJobOfCompany(username);*/

            

            for (int i = listJob.Count - 1; i >= 0;--i)
            {

                Company com = dao.findCompany(listJob[i].UserNameCompany);
                
                try
                {
                    if ((txtSearchJob.Text == ""  || txtSearchJob.Text.IndexOf(listJob[i].PositionName, StringComparison.OrdinalIgnoreCase) != -1)
                    && (tbSalary.Value >= listJob[i].getSalary() || tbSalary.Value == 3)
                   && (cbAddress.Text == "" || com.address.IndexOf(cbAddress.Text, StringComparison.OrdinalIgnoreCase) != -1 )
                   && (cbNameJob.Text == "" || cbNameJob.Text.IndexOf(listJob[i].PositionName, StringComparison.OrdinalIgnoreCase) != -1 ))
                    {
                        
                        UCListJob uc = new UCListJob(listJob[i], com, isUV, username, (option == 0 && !isUV));
                        flwJobsNow.Controls.Add(uc);
                        /*MessageBox.Show(com.username);*/


                    }
                } catch(Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
                /*foreach (JobPositions item in listJob)
                {
                    Company com = findCompany(item.UserNameCompany);


                    try
                    {
                        if ((txtSearchJob.Text == ""  || txtSearchJob.Text.IndexOf(item.PositionName, StringComparison.OrdinalIgnoreCase) != -1)
                        && (tbSalary.Value >= item.getSalary() || tbSalary.Value == 3)
                       && (cbAddress.Text == "" || com.address.IndexOf(cbAddress.Text, StringComparison.OrdinalIgnoreCase) != -1)
                       && (cbNameJob.Text == "" || cbNameJob.Text.IndexOf(item.PositionName, StringComparison.OrdinalIgnoreCase) != -1))
                        {
                            UCListJob uc = new UCListJob(item, com, isUV, username);
                            flwJobsNow.Controls.Add(uc);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.ToString());
                    }
*/
                    //&& item.Salary.Any(char.IsDigit)
                }

        }


        private void lblOffSalary_Click(object sender, EventArgs e)
        {

        }

        private void tbSalary_Scroll(object sender, ScrollEventArgs e)
        {
            
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            ucListJob1_Load(sender, e);
        }

        private void tbSalary_Scroll_1(object sender, ScrollEventArgs e)
        {
            lblOffSalary.Text = tbSalary.Value.ToString() + " Triệu Đồng";
        }

        private void guna2PictureBox3_Click(object sender, EventArgs e)
        {

        }

        private void flwJobsNow_Paint(object sender, PaintEventArgs e)
        {

        }

        private void guna2CirclePictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void guna2ControlBox1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnJobFavourite_Click(object sender, EventArgs e)
        {
            
            this.option = 2;
            populateListJob();   
        }
    }
}
