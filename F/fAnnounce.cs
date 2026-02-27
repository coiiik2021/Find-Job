using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Management;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DoAn
{
    public partial class fAnnounce : Form
    {
        public fAnnounce(string ob)
        {
            InitializeComponent();
            txtObject.Text = ob;
            this.StartPosition = FormStartPosition.Manual;
            this.Location = new Point(750, 350);
        }


        private void guna2Button1_Click(object sender, EventArgs e)
        {
            this.Close();
            
        }

        private void guna2HtmlLabel1_Click(object sender, EventArgs e)
        {

        }
    }
}
