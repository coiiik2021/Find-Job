using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DoAn
{
    public class Announce
    {

        public string title {  get; set; }
        public string content {  get; set; }
        public DateTime date { get; set; }  
        public Announce(string title, string content, DateTime date)
        {
            this.title = title;
            this.content = content;
            this.date = date;
        }

        public Announce() { }
    }
}
