using DoAn.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DoAn
{
    public partial class fMain : Form
    {
        string username;
        bool isUV;

        DAO dao = new DAO();
        imageByte img = new imageByte();
        public fMain(string user, bool isUV)
        {
            InitializeComponent();
            username = user;
            this.isUV = isUV;
            setup();
            lblUserName.Text = username;
            fillImage();
        }

        private void populateJobHistory()
        {

            flwListJob.Controls.Clear();
            UCOVCompany uc = new UCOVCompany(username, isUV);
            uc.Width = flwListJob.Width;
            uc.Height = flwListJob.Height;

            flwListJob.Controls.Add(uc);
            
        }


        private void fMain_Load(object sender, EventArgs e)
        {
            
           
        }

        void setup()
        {
            if (isUV)
            {
                
                populateListJobUV();
            }
            else
            {
                
                btnHistory.Text = "Apply";
                populateJobHistory();
            }
        }

     

      
        private void populateListJobUV()
        {
            flwListJob.Controls.Clear();
            UCOverV uc = new UCOverV(isUV, username, true);
            uc.Width = flwListJob.Width;
            uc.Height = flwListJob.Height;
            flwListJob.Controls.Add(uc);
           
        }


        private void flwListJob_Paint(object sender, PaintEventArgs e)
        {

        }

        private void guna2PictureBox1_Click(object sender, EventArgs e)
        {
           
            
        }

        private void guna2PictureBox2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void guna2Button5_Click(object sender, EventArgs e)
        {
            if (isUV)
            {
                flwListJob.Controls.Clear();
                /*container(new UCFrofile());*/
                UCFrofile uc = new UCFrofile(username);
                uc.Width = flwListJob.Width;
                uc.Height = flwListJob.Height;
                flwListJob.Controls.Add(uc);
            } else
            {
                flwListJob.Controls.Clear();
                /*container(new UCFrofile());*/
                UCProfileCT uc = new UCProfileCT(username);
                uc.Width = flwListJob.Width;
                uc.Height = flwListJob.Height;
                flwListJob.Controls.Add(uc);
            }
        }


        private void bthHistory_Click(object sender, EventArgs e)
        {
            flwListJob.Controls.Clear();
            UCOverV uc = new UCOverV(isUV, username, false);
            uc.Width = flwListJob.Width;
            uc.Height = flwListJob.Height;
            flwListJob.Controls.Add(uc);
        }

        private void guna2Button3_Click(object sender, EventArgs e)
        {
            flwListJob.Controls.Clear();
            /*container(new UCFrofile());*/
            UCCV uc = new UCCV(username, isUV);
            
            uc.Width = flwListJob.Width;
            uc.Height = flwListJob.Height;
            flwListJob.Controls.Add(uc);
        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            flwListJob.Controls.Clear();
            /*container(new UCFrofile());*/
            UCSetting uc = new UCSetting(username, isUV);
            uc.Width = flwListJob.Width;
            uc.Height = flwListJob.Height;
            flwListJob.Controls.Add(uc);
        }
        void fillImage()
        {
            string imgv = dao.GetImage(username, isUV);
            if(imgv !="")
            {
                pcUser.Image = img.ConvertStringtoImage(imgv);
            }
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            fLogin f = new fLogin();
            f.Show();
            this.Hide();
        }

        private void ptUser_Click(object sender, EventArgs e)
        {

        }

        private void btnOverView_Click(object sender, EventArgs e)
        {
            
            setup();
        }

        private void btnThongBao_Click(object sender, EventArgs e)
        {
            
             fListThongBao f = new fListThongBao(username, isUV);
                f.Show();
            
        }

        private void btnCalendar_Click(object sender, EventArgs e)
        {
            flwListJob.Controls.Clear();
            /*container(new UCFrofile());*/
            UCCalendar uc = new UCCalendar(username, isUV);
            uc.Width = flwListJob.Width;
            uc.Height = flwListJob.Height;
            flwListJob.Controls.Add(uc);
        }
    }
}
