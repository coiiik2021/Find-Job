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
    public partial class fDetailAnnounce : Form
    {
        public fDetailAnnounce(Announce a)
        {
            
            Time t = new Time();
            
            
            InitializeComponent();
            lblDate.Text =t.thayDoi(a.date);
            lblContent.Text = a.content;
            lblTitel.Text = a.title;
            this.StartPosition = FormStartPosition.Manual;
            this.Location = new Point(750, 350);
        }

        private void lblTitleListJob_Click(object sender, EventArgs e)
        {

        }

        private void guna2HtmlLabel2_Click(object sender, EventArgs e)
        {

        }
    }
}
