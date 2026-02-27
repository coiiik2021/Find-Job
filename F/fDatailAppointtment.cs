using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace DoAn
{
    public partial class fDatailAppointtment : Form
    {
        Tuple<string, DateTime> t;
        DAO dao = new DAO();
        bool isUV;
        string obj;


        public fDatailAppointtment(Tuple<string, DateTime> t, bool isUV)
        {
            this.t = t;
            this.isUV = isUV;
            this.obj = dao.appointment(t.Item1, t.Item2);
            InitializeComponent();
            this.StartPosition = FormStartPosition.Manual;
            this.Location = new Point(750, 350);
            
            fill();
            
            
            if (!isUV)
            {
                btnReject.Visible = false;

            } else
            {
                btnReschedule.Visible = false;
            }
        }

        void fill()
        {

            
            
            lblDate.Text = t.Item2.ToString("yyyy-MM-dd");
            lblName.Text = !isUV ? dao.findCandidateUV(obj).FullName : dao.findCompany(obj).nameCompany;
            lblDatailNote.Text = dao.getNoteAppointment(t.Item1, t.Item2);
        }

        private void btnDetail_Click(object sender, EventArgs e)
        {
            
            if(dao.rejectAppointment(obj, t.Item1))
            {
                fAnnounce f = new fAnnounce("Reject suggess");
                this.Close();
                f.Show();
            } else
            {
              fAnnounce f = new fAnnounce("Reject Error");
              f.Show();
            }
            
        }

        private void btnReschedule_Click(object sender, EventArgs e)
        {
           
           
            FOppoint f = new FOppoint(t.Item1, obj, false);

            f.Show();
            this.Hide();
        }
    }
}
