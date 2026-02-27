using DoAn.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DoAn
{
    public partial class fListUVApply : Form
    {
        JobPositions job;
        DAO dao = new DAO();
        public fListUVApply(JobPositions job)
        {
            this.job = job;
            InitializeComponent();
            fillUngVien();

        }

        void fillUngVien()
        {
            List<UngVien> listUV = dao.listUVApply(job.PosittionID);
            for(int i = listUV.Count - 1; i >= 0; i--)
            {
                Company com = dao.findCompany(job.UserNameCompany);
                JobInfor jobInfor = dao.GetInfor(job.PosittionID);
                
                UCListUV uc = new UCListUV(listUV[i], com.username, job, jobInfor.Deadline);
                flwListUngVien.Controls.Add(uc);
            }
        }
    }
}
