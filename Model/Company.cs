using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DoAn.Model
{
    public class Company
    {//username, email, sdt, passwd, nameCompany, addres
        public string username { get; set; }
        public string passwd { get; set; }
        public string email { get; set; }
        public string sdt {  get; set; }
        public string nameCompany {  get; set; }
        public string address {  get; set; }
        public string image {  get; set; }

        public Company() { }
        public Company(string username, string email, string sdt, string passwd, string nameCompany, string address, string image)
        {
            this.username=username;
            this.passwd=passwd;
            this.email=email;
            this.sdt = sdt;
            this.nameCompany=nameCompany;
            this.address=address;
            this.image=image;
        }
    }
}
