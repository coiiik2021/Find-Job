using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DoAn.Properties
{
    public partial class UCListAnnounce : UserControl
    {
        Announce announce;
        public UCListAnnounce(Announce a)
        {
            this.announce = a;
            InitializeComponent();
            Time t = new Time();
            lblDate.Text =t.thayDoi(a.date);
        }

        private void btnDetail_Click(object sender, EventArgs e)
        {
            fDetailAnnounce f = new fDetailAnnounce(announce);
            f.Show();
        }
    }
}
