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
    public partial class FOppoint : Form
    {
        string username, obj;
        DAO dao = new DAO();
        bool isAdd;
        
        public FOppoint(string username, string obj, bool add)
        {
            
            this.username = username;
            this.obj = obj;
            this.isAdd = add;
            InitializeComponent();
            this.StartPosition = FormStartPosition.Manual;
            this.Location = new Point(750, 350);
            if (!isAdd)
            {
                btnAdd.Text = "Reschedule";
            }
        }

        private void FOppoint_Load(object sender, EventArgs e)
        {

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if(isAdd)
            {
                if (dao.checkAppointment(username, obj))
                {
                    fAnnounce f = new fAnnounce(string.Format("An appointment has been scheduled {0}", dao.findCandidateUV(obj).FullName));
                    this.Hide();
                    f.Show();

                }
                else
                {
                    if (dao.addAppointment(username, obj, dtDate.Value, txtNote.Text))
                    {
                        fAnnounce f = new fAnnounce("Schedule appointment successfully");
                        this.Hide();
                        f.Show();
                    }
                    else
                    {
                        fAnnounce f = new fAnnounce(string.Format("{0} Had an appointment in advance", dao.findCandidateUV(obj).FullName));
                        f.Show();
                    }
                }

            }
            else
            {
                if (dao.updateAppoinment(username, obj, dtDate.Value, txtNote.Text))
                {
                    fAnnounce f1 = new fAnnounce("Rescheduled appointment successfully");
                    this.Hide();
                    f1.Show();
                }
                else
                {
                     
                    fAnnounce f1 = new fAnnounce("You or that person has an appointment");
                    f1.Show();

                }
            }
           

        }
    }
}
