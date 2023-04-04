using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Web;

namespace CCLUB.API.Helpers
{
    public static class PersianDate
    {


        public static string DateToString(DateTime dt)

        {

            PersianCalendar pc = new PersianCalendar();

            try

            {
                int m = pc.GetMonth(dt);
                int d = pc.GetDayOfMonth(dt);
                return (pc.GetYear(dt) + "/" + m.ToString().PadLeft(2, '0') + "/" + d.ToString().PadLeft(2, '0'));

            }

            catch

            {

                return "";

            }

        }

        public static string GetPersianDate()
        {
            //DateTime d = new DateTime();
            return DateToString(DateTime.Now);

        }

        public static string GetPersianDateYearCrop()
        {
            //DateTime d = new DateTime();
            return DateToString(DateTime.Now).Remove(0,2);

        }

        public static string GetPersianDate(string persianDate , int offsetDay)
        {
            return DateToString(ToGeorgianDateTime(persianDate).AddDays(offsetDay));
        }

        
        public static DateTime ToGeorgianDateTime(this string persianDate)
        {
            int year = 0; int month = 0; int day = 0;
            if (persianDate.Length == 10)
            {
                year = Convert.ToInt32(persianDate.Substring(0, 4));
                month = Convert.ToInt32(persianDate.Substring(5, 2));
                day = Convert.ToInt32(persianDate.Substring(8, 2));
            }
            else if (persianDate.Length == 8)
            {
                year = Convert.ToInt32("13"+persianDate.Substring(0, 2));
                month = Convert.ToInt32(persianDate.Substring(3,2));
                day = Convert.ToInt32(persianDate.Substring(6, 2));
            }
            DateTime georgianDateTime = new DateTime(year, month, day, new System.Globalization.PersianCalendar());
            return georgianDateTime;
        }

        public static bool ValidateParsianDate(string datestr)
        {
            return IsValidDate(datestr);
            //bool status = true;

            //try
            //{
            //    PersianCalendar persianCalendar = new PersianCalendar();
            //    var dateParts = datestr.Split(new char[] { '/' }).Select(d => int.Parse(d)).ToArray();
            //    var date = persianCalendar.ToDateTime(dateParts[2], dateParts[1], dateParts[0], 0, 0, 0, 0);
            //}
            //catch (Exception ex)
            //{
            //    string msg = ex.Message;
            //    status = false;
            //}

            //return status;
        }

        public static bool IsValidDate(string date)
        {
            var regex = new Regex("^\\d{ 4 } /\\d{ 2}/\\d{ 2}$");
            var arrPattern = new[] {
            new Regex("^\\d{4}/\\d{2}/\\d{2}$"),
            new Regex("^\\d{ 4 } /\\d{ 2}/\\d{ 1}$"),
            new Regex("^\\d{ 4 } /\\d{ 1}/\\d{ 2}$"),
            new Regex("^\\d{ 4 } /\\d{ 1}/\\d{ 1}$"),
            new Regex("^\\d{ 2 } /\\d{ 2}/\\d{ 2}$"),
            new Regex("^\\d{ 2 } /\\d{ 2}/\\d{ 1}$"),
            new Regex("^\\d{ 2 } /\\d{ 1}/\\d{ 2}$"),
            new Regex("^\\d{ 2 } /\\d{ 1}/\\d{ 1}")
        };
            const int kabise = 1387;
            var year = 0;
            var mounth = 0;
            var day = 0; var flag = false;
            foreach (var t in arrPattern)
            {
                if (t.IsMatch(date))
                    flag = true;
            }
            if (flag == false) return flag;
            //جدا کننده تاریخ می تواند یکی از این کاراکترها باشد
            var splitDate = date.Split('/', '-', ':');
            year = Convert.ToInt32(splitDate[0]);
            mounth = Convert.ToInt32(splitDate[1]);
            day = Convert.ToInt32(splitDate[2]);
            if (mounth > 12 || mounth <= 0)
                flag = false;
            else
            {
                if (mounth < 7)
                {
                    if (day > 31)
                    {
                        flag = false;
                    }
                }
                if (mounth != 12) return flag;
                var t = (year - kabise) % 4;
                if ((year - kabise) % 4 == 0)
                {
                    if (day >= 31)
                        flag = false;
                }
                else if (day >= 30)
                    flag = false;
            }
            return flag;
        }

    }

    public class PersianCulture : CultureInfo
    {
        private readonly Calendar cal;
        private readonly Calendar[] optionals;

        /// <summary>
        /// </summary>
        /// <param name="cultureName">fa-IR</param>
        /// <param name="useUserOverride">true</param>

        public PersianCulture()
            : this("fa-IR", true)
        {
        }

      

        public PersianCulture(string cultureName, bool useUserOverride)
            : base(cultureName, useUserOverride)
        {
            //Temporary Value for cal.
            cal = base.OptionalCalendars[0];

            //populating new list of optional calendars.
            var optionalCalendars = new List<Calendar>();
            optionalCalendars.AddRange(base.OptionalCalendars);
            optionalCalendars.Insert(0, new PersianCalendar());


            Type formatType = typeof(DateTimeFormatInfo);
            Type calendarType = typeof(Calendar);


            PropertyInfo idProperty = calendarType.GetProperty("ID", BindingFlags.Instance | BindingFlags.NonPublic);
            FieldInfo optionalCalendarfield = formatType.GetField("optionalCalendars",
                                                                  BindingFlags.Instance | BindingFlags.NonPublic);

            //populating new list of optional calendar ids
            var newOptionalCalendarIDs = new Int32[optionalCalendars.Count];
            for (int i = 0; i < newOptionalCalendarIDs.Length; i++)
                newOptionalCalendarIDs[i] = (Int32)idProperty.GetValue(optionalCalendars[i], null);

            optionalCalendarfield.SetValue(DateTimeFormat, newOptionalCalendarIDs);

            optionals = optionalCalendars.ToArray();
            cal = optionals[0];
            DateTimeFormat.Calendar = optionals[0];

            DateTimeFormat.MonthNames = new[] { "فروردین", "اردیبهشت", "خرداد", "تیر", "مرداد", "شهریور", "مهر", "آبان", "آذر", "دی", "بهمن", "اسفند", "" };
            DateTimeFormat.MonthGenitiveNames = new[] { "فروردین", "اردیبهشت", "خرداد", "تیر", "مرداد", "شهریور", "مهر", "آبان", "آذر", "دی", "بهمن", "اسفند", "" };
            DateTimeFormat.AbbreviatedMonthNames = new[] { "فروردین", "اردیبهشت", "خرداد", "تیر", "مرداد", "شهریور", "مهر", "آبان", "آذر", "دی", "بهمن", "اسفند", "" };
            DateTimeFormat.AbbreviatedMonthGenitiveNames = new[] { "فروردین", "اردیبهشت", "خرداد", "تیر", "مرداد", "شهریور", "مهر", "آبان", "آذر", "دی", "بهمن", "اسفند", "" };


            DateTimeFormat.AbbreviatedDayNames = new string[] { "ی", "د", "س", "چ", "پ", "ج", "ش" };
            DateTimeFormat.ShortestDayNames = new string[] { "ی", "د", "س", "چ", "پ", "ج", "ش" };
            DateTimeFormat.DayNames = new string[] { "یکشنبه", "دوشنبه", "ﺳﻪشنبه", "چهارشنبه", "پنجشنبه", "جمعه", "شنبه" };

            DateTimeFormat.AMDesignator = "ق.ظ";
            DateTimeFormat.PMDesignator = "ب.ظ";


            DateTimeFormat.ShortDatePattern = "yyyy/MM/dd";
            DateTimeFormat.LongDatePattern = "yyyy/MM/dd";

            DateTimeFormat.SetAllDateTimePatterns(new[] { "yyyy/MM/dd" }, 'd');
            DateTimeFormat.SetAllDateTimePatterns(new[] { "dddd, dd MMMM yyyy" }, 'D');
            DateTimeFormat.SetAllDateTimePatterns(new[] { "yyyy MMMM" }, 'y');
            DateTimeFormat.SetAllDateTimePatterns(new[] { "yyyy MMMM" }, 'Y');


        }

        public override Calendar Calendar
        {
            get { return cal; }
        }

        public override Calendar[] OptionalCalendars
        {
            get { return optionals; }
        }



    }

}