using System;
using System.Globalization;

namespace SICER.EXT.TOSAP.Libreria.Extensions
{
    public static class DateTimeExtensions
    {
        /// <summary>
        /// Returns the first day of the week that the specified date.
        /// </summary>
        /// <param name="dayInWeek">Day in the week</param>
        /// <param name="cultureInfo">Is it doesnt especified, we use the current culture</param>
        /// <returns>First day of the week</returns>
        public static DateTime GetFirstDayOfWeek(this DateTime dayInWeek, CultureInfo cultureInfo = null)
        {
            if (cultureInfo == null) cultureInfo = CultureInfo.CurrentCulture;

            DayOfWeek firstDay = cultureInfo.DateTimeFormat.FirstDayOfWeek;
            DateTime firstDayInWeek = dayInWeek.Date;
            while (firstDayInWeek.DayOfWeek != firstDay)
                firstDayInWeek = firstDayInWeek.AddDays(-1);

            return firstDayInWeek;
        }

        /// <summary>
        /// Returns the last day of the week that the specified date.
        /// </summary>
        /// <param name="dayInWeek">Day in the week</param>
        /// <param name="cultureInfo">Is it doesnt especified, we use the current culture</param>
        /// <returns>Last day of the week</returns>
        public static DateTime GetLastDayOfWeek(this DateTime dayInWeek, CultureInfo cultureInfo = null)
        {
            DateTime firstDayInWeek = dayInWeek.GetFirstDayOfWeek(cultureInfo);
            DateTime lastDayInWeek = firstDayInWeek.AddDays(6);

            return lastDayInWeek;
        }

        /// <summary>
        /// Returns the first day of the year that the specified date.
        /// </summary>
        /// <param name="dayInYear">Day in the year</param>
        /// <returns>First day of the year</returns>
        public static DateTime GetFirstDayOfYear(this DateTime dayInYear)
        {
            int year = dayInYear.Year;
            DateTime firstDay = new DateTime(year, 1, 1);

            return firstDay;
        }

        /// <summary>
        /// Returns the last day of the year that the specified date.
        /// </summary>
        /// <param name="dayInYear">Day in the year</param>
        /// <returns>Last day of the year</returns>
        public static DateTime GetLastDayOfYear(this DateTime dayInYear)
        {
            int year = dayInYear.Year;
            DateTime lastDay = new DateTime(year, 12, 31);

            return lastDay;
        }
    }
}
