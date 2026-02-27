using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DoAn.Model
{
    public class UngVien
    {
        public string username {  get; set; }
        public string passwd { get; set; }
        public string phone {  get; set; }
        public string email { get; set; }
        public string image { get; set; }

        public UngVien() { }

        public UngVien(string username, string passwd, string phone, string email, string image)
        {
            this.username=username;
            this.passwd=passwd;
            this.phone=phone;
            this.email=email;
            this.image = image;
        }

    }
}
