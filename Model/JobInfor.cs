using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Bunifu.UI.WinForms.BunifuSnackbar;

namespace DoAn.Model
{
    public class JobInfor
    {
        /*DateSub DATE,
    GenderReq bit,
	DegreeReq varchar(50),
	Career varchar(50),
	rank varchar(50),
	numberOfRecruits int,
	experienceReq varchar(50),
	fromOfWork varchar(50),
    PositionID INT,*/

        public bool Gender {  get; set; }
        public int number {  get; set; }
        public string certificate {  get; set; }
        public string address {  get; set; }
        public string experience {  get; set; }
        public DateTime Deadline { get; set; }

        public JobInfor() { }

        public JobInfor(bool gender, int number, string certificate, string address, string experience, DateTime Deadline)
        {
            Gender=gender;
            this.number=number;
            this.certificate=certificate;
            this.address=address;
            this.experience=experience;
            this.Deadline=Deadline;
        }
    }
}
