using DoAn.F;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DoAn
{
    public partial class UCCalendar : UserControl
    {
        private int month, year;

        string username;
        bool isUV;
        public UCCalendar(string username, bool isUV)
        {
            DateTime now = DateTime.Now;
            month = now.Month;
            year = now.Year;
            this.username = username;
            this.isUV = isUV;
            InitializeComponent();
            displaDays();
        }

        private void UCCalendar_Load(object sender, EventArgs e)
        {
            
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            daycontainer.Controls.Clear();
            if(month == 12)
            {
                month = 1;
                year +=1;
            } else month++;
            displaDays();
            /*string monthname = DateTimeFormatInfo.CurrentInfo.MonthNames[month];
            lbdate.Text = monthname + " " + year;
            DateTime starofthemonth = new DateTime(month, month, 1);
            int days = DateTime.DaysInMonth(month, month);
            int dayofweek = Convert.ToInt32(starofthemonth.DayOfWeek.ToString("D"));
            for (int i = 1; i < dayofweek; i++)
            {
                UCBlank ucblank = new UCBlank();
                daycontainer.Controls.Add(ucblank);
            }
            for (int i = 1; i < days; i++)
            {
                UCDay ucday = new UCDay();
                ucday.days(i);
                daycontainer.Controls.Add(ucday);
            }*/
        }

        private void btnPrevious_Click(object sender, EventArgs e)
        {
            daycontainer.Controls.Clear();
            if(month == 1)
            {
                month = 12;
                year -=1;
            }else month--;
            displaDays();
            /*string monthname = DateTimeFormatInfo.CurrentInfo.MonthNames[month];
            lbdate.Text = monthname + " " + year;
            DateTime starofthemonth = new DateTime(month, month, 1);
            int days = DateTime.DaysInMonth(month, month);
            int dayofweek = Convert.ToInt32(starofthemonth.DayOfWeek.ToString("D"));
            for (int i = 1; i < dayofweek; i++)
            {
                UCBlank ucblank = new UCBlank();
                daycontainer.Controls.Add(ucblank);
            }
            for (int i = 1; i < days; i++)
            {
                UCDay ucday = new UCDay();
                ucday.days(i);
                daycontainer.Controls.Add(ucday);
            }*/
        }

        private void displaDays()
        {
            
            string monthname =  DateTimeFormatInfo.CurrentInfo.MonthNames[month - 1];

            lbdate.Text = monthname + " " + year;

            DateTime starofthemonth = new DateTime(year, month, 1);
            int days = DateTime.DaysInMonth(year, month) + 1;
            int dayofweek = Convert.ToInt32(starofthemonth.DayOfWeek.ToString("D"));
            for (int i = 1; i < dayofweek; i++)
            {
                UCBlank ucblank = new UCBlank();
                daycontainer.Controls.Add(ucblank);
            }
            for (int i = 1; i < days; i++)
            {
                UCDay ucday = new UCDay(username, new DateTime(year, month, i), isUV);
                
                daycontainer.Controls.Add(ucday);
            }
        }
    }
}
