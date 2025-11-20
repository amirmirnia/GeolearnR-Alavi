using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Core.TMU.Convertor
{
    public static class ConvertTime
    {
        public static void ConvertTimeSpan(ref string h, ref string m, ref string s)
        {
             var secend = (double.Parse(s) - (Math.Floor((double.Parse(s) / 60)) * 60)).ToString("00");//s=170 ثانیه
            var minet= ((double.Parse(m) - (Math.Floor((double.Parse(m) / 60)) * 60)) + Math.Floor((double.Parse(s) / 60))).ToString("00");//s=190دقیقه
             h = (double.Parse(h) + Math.Floor((double.Parse(m) / 60))).ToString("00");//s=12 ساعت
            m = minet;
            s = secend;

        }
        public static string ToTime(this DateTime time)
        {
            PersianCalendar PC = new PersianCalendar();
            return PC.GetYear(time) + "/" + PC.GetMonth(time).ToString("00") + "/" + PC.GetDayOfMonth(time).ToString("00");
        }


        public static string ToMiladi(this DateTime time)
        {
            GregorianCalendar pc = new GregorianCalendar();
            return pc.GetYear(time) + "/" + pc.GetMonth(time) + "/" + pc.GetDayOfMonth(time);
        }
        public static string difference(DateTime firsttime, DateTime secondtime)
        {
            TimeSpan diff = secondtime.Subtract(firsttime);
            TimeSpan diff1 = secondtime - firsttime;

            String diff2 = (secondtime - firsttime).TotalDays.ToString();

            return diff2;
        }
        public static int Compare(DateTime firsttime, DateTime secondtime)
        {

            int temp = DateTime.Compare(firsttime, secondtime);
            if (temp == 0)
            {
                return 0;
            }

            else if (temp == 1) //بزرگ تر از firsttime
            {
                return 1;
            }

            else if (temp == -1) //کوچک تر از secondtime
            {
                return -1;
            }

            return 2;

        }


    }
}
