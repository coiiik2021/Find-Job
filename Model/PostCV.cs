using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DoAn.Model
{
    public class PostCV
    {
        public int ID { get; set; }
        public string username {  get; set; }
        public string NamePost { get; set; }
        public string Salary { get; set; }
        public string Address { get; set; }
        public PostCV() { }
        public int getSalary()
        {
            if (new string(Salary.Where(char.IsDigit).ToArray()) == "") return 0;
            return int.Parse(new string(Salary.Where(char.IsDigit).ToArray()));
        }
        public PostCV(int id, string username, string namePost, string salary, string address)
        {
            this.ID = id;
            this.username=username;
            this.NamePost=namePost;
            this.Salary=salary;
            this.Address=address;
        }
    }
}
