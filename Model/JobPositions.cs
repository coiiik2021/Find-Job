using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DoAn
{
    public class JobPositions : IComparable<JobPositions>
    {

        public int PosittionID { get; set; }
        public string UserNameCompany{ get; set; }
        public string PositionName { get; set; }

        public string Salary { get;  set; }

        public DateTime datePostJob {  get; set; }

        public int getSalary()
        {
            if (new string(Salary.Where(char.IsDigit).ToArray()) == "") return 0;
            return int.Parse(new string(Salary.Where(char.IsDigit).ToArray()));
        }

        public JobPositions()
        {

        }

        public JobPositions(int posittionID, string userNameCompany, string positionName, string salary, DateTime datePostJob)
        {
            PosittionID=posittionID;
            UserNameCompany=userNameCompany;
            PositionName=positionName;
            Salary=salary;
            this.datePostJob=datePostJob;
        }

        public int CompareTo(JobPositions other)
        {
            return PosittionID.CompareTo(other.PosittionID);
        }
    }
}
