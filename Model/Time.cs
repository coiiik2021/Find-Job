using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DoAn
{
    public class Time
    {

        public Time() { }

        public string thayDoi(DateTime dateTime)
        {
            TimeSpan time = (DateTime.Now).Subtract(dateTime);
            int day = time.Days;
            int hourse = time.Hours;
            int minute = time.Minutes;
            int second = time.Seconds;
            return "Time " + ((day <= 0) ? "" : day +"d ") + ((hourse <= 0) ? "" : hourse + "h ") + ((minute <= 0) ? "" : minute + "m ") + ((second <= 0) ? "" : second + "s");
        }

    }
}
