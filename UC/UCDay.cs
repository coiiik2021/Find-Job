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
    public partial class UCDay : UserControl
    {
        DateTime days;
        string username;
        DAO dao = new DAO();
        string kq;
        bool isUV;
        public UCDay(string username, DateTime days, bool isUV)
        {
            this.days=days;
            this.username=username;
            this.isUV=isUV;
            InitializeComponent();
            fill();
            
        }
        public void fill()
        {
            lbdays.Text = days.Day.ToString();
            string kq = dao.appointment(username, days);
            this.kq = isUV ?  dao.findCompany(kq).nameCompany : dao.findCandidateUV(kq).FullName;
            
            lblObject.Text = this.kq;
            if(kq == "") { 
                btnDetail.Visible = false;
            }
            
        }

        private void UCDay_Load(object sender, EventArgs e)
        {

        }

        private void btnDetail_Click(object sender, EventArgs e)
        {
            
            
            fDatailAppointtment f = new fDatailAppointtment(Tuple.Create(username, days), isUV);
            f.Show();
        }
    }
}
