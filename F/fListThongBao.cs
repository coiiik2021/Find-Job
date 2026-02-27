using DoAn.Properties;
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
    public partial class fListThongBao : Form
    {
        DAO dao = new DAO();
        string username;
        bool isUV;
        public fListThongBao(string username, bool isUV)
        {
            InitializeComponent();
            this.username=username;
            this.isUV=isUV;
            this.StartPosition = FormStartPosition.Manual;
            this.Location = new Point(250, 200);
        }



        private void btnButtonExit_Click(object sender, EventArgs e)
        {
            this.Hide();
        }

        private void fListThongBao_Load(object sender, EventArgs e)
        {
            List<Announce> list = isUV ? dao.fillAnnounceUV(username) : dao.fillAnnounceCompany(username);
            /*flwListAnnounce.Height = list.Count;*/
            /*flwListAnnounce.Width = fListThongBao*/

            
            for(int i= list.Count - 1; i > 0; i--)
            {
                UCListAnnounce uc = new UCListAnnounce(list[i]);
                //uc.Width = flwListAnnounce.Width;
               
                flwListAnnounce.Controls.Add(uc);
            }
        }
    }
}
