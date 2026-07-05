using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace ServiceLayer.Extensions
{
    public static class DateTimeExtensions
    {
        public static string ToShamsi(this DateTime date)
        {
            var pc = new PersianCalendar();

            return $"{pc.GetYear(date)}/{pc.GetMonth(date):00}/{pc.GetDayOfMonth(date):00}";
        }
    }
}
