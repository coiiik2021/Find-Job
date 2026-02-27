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
    public partial class fLoading : Form
    {
        string username;
        bool isUV;
        public fLoading(string user, bool isUV)
        {
            InitializeComponent();
            username = user;
            this.isUV = isUV;
        }
        

        

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (guna2CircleProgressBar1.Value == 100)
            {
                timer1.Stop();
                this.Close();
                fMain m = new fMain(username, isUV);
                m.ShowDialog();
            }
            else
            {
                guna2CircleProgressBar1.Value += 3;
                label_value.Text = (Convert.ToInt32(label_value.Text) + 1).ToString();
            }
        }
        private void fLoading_Load(object sender, EventArgs e)
        {
            guna2ShadowForm1.SetShadowForm(this);
            timer1.Start();
        }
    }
}
