using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DoAn.Model
{
    public class JobDesORReq
    {
       
        public string txt1 { get; set; }
        public string txt2 { get; set; }
        public string txt3 { get; set; }  
        

       
        public JobDesORReq() { }

        public JobDesORReq(string txt1, string txt2, string txt3)
        {
            this.txt1 = txt1;
            this.txt2 = txt2;
            this.txt3 = txt3;
        }
        
    }
}
