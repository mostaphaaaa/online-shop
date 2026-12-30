using MD.PersianDateTime;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace OnlineShop.Application.Convertors
{
    public static class DateConvertor
    {
        public static string ToShamsi(this DateTime date)
        {
            PersianCalendar pc = new PersianCalendar();
            return pc.GetYear(date) + "/" +
                pc.GetMonth(date).ToString("00") + "/" +
                pc.GetDayOfMonth(date).ToString("00");
        }
        public static string ToShamsiWhitTime(this DateTime date)
        {
            PersianCalendar pc = new PersianCalendar();
            return pc.GetYear(date) + "/" +
                pc.GetMonth(date).ToString("00") + "/" +
                pc.GetDayOfMonth(date).ToString("00") + "-" +
                pc.GetHour(date).ToString("00") + ":" +
                pc.GetMinute(date).ToString("00");
        }

        public static DateTime ToMiladi( string date)
        {
            PersianDateTime persianDateTime = PersianDateTime.Parse(date);
            return persianDateTime.ToDateTime();
        }

        public static string GetDateNow(this DateTime date)
        {
            var pc = new PersianCalendar();
            var now = date;

            string[] months =
            {
                "فروردین","اردیبهشت","خرداد","تیر","مرداد","شهریور","مهر","آبان","آذر","دی","بهمن","اسفند"
            };

            int day=pc.GetDayOfMonth(now);
            int month=pc.GetMonth(now);
            int year=pc.GetYear(now);

            return $"{day}  {months[month-1]} {year}";

        }
        public static string GetDateWhitParameter( DateTime date)
        {
            var pc = new PersianCalendar();
            var now = date;

            string[] months =
            {
                "فروردین","اردیبهشت","خرداد","تیر","مرداد","شهریور","مهر","آبان","آذر","دی","بهمن","اسفند"
            };

            int day=pc.GetDayOfMonth(now);
            int month=pc.GetMonth(now);
            int year=pc.GetYear(now);

            return $"{day}  {months[month-1]} {year}";

        }
    }
}
