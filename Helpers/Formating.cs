
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;


namespace CCLUB.API.Helpers
{
    public static class Formating
    {
       

        private static string ToEngineeringNotation(this double d)
        {
            double exponent = Math.Log10(Math.Abs(d));
            if (Math.Abs(d) >= 1)
            {
                switch ((int)Math.Floor(exponent))
                {
                    case 0:
                    case 1:
                    case 2:
                        return d.ToString();
                    case 3:
                    case 4:
                    case 5:
                        return (d / 1e3).ToString() + "k";
                    case 6:
                    case 7:
                    case 8:
                        return (d / 1e6).ToString() + "M";
                    case 9:
                    case 10:
                    case 11:
                        return (d / 1e9).ToString() + "G";
                    case 12:
                    case 13:
                    case 14:
                        return (d / 1e12).ToString() + "T";
                    case 15:
                    case 16:
                    case 17:
                        return (d / 1e15).ToString() + "P";
                    case 18:
                    case 19:
                    case 20:
                        return (d / 1e18).ToString() + "E";
                    case 21:
                    case 22:
                    case 23:
                        return (d / 1e21).ToString() + "Z";
                    default:
                        return (d / 1e24).ToString() + "Y";
                }
            }
            else if (Math.Abs(d) > 0)
            {
                switch ((int)Math.Floor(exponent))
                {
                    case -1:
                    case -2:
                    case -3:
                        return (d * 1e3).ToString() + "m";
                    case -4:
                    case -5:
                    case -6:
                        return (d * 1e6).ToString() + "μ";
                    case -7:
                    case -8:
                    case -9:
                        return (d * 1e9).ToString() + "n";
                    case -10:
                    case -11:
                    case -12:
                        return (d * 1e12).ToString() + "p";
                    case -13:
                    case -14:
                    case -15:
                        return (d * 1e15).ToString() + "f";
                    case -16:
                    case -17:
                    case -18:
                        return (d * 1e18).ToString() + "a";
                    case -19:
                    case -20:
                    case -21:
                        return (d * 1e21).ToString() + "z";
                    default:
                        return (d * 1e24).ToString() + "y";
                }
            }
            else
            {
                return "0";
            }
        }
        public static double GetRandomNumber(double minimum, double maximum)
        {
            Random random = new Random();
            return random.NextDouble() * (maximum - minimum) + minimum;
        }


        public static string GetEnglishNumber(string persianNumber)
        {
           
            return persianNumber.Replace("۰", "0").Replace("۱", "1").Replace("۲", "2").Replace("۳", "3").Replace("۴", "4").Replace("۵", "5").Replace("۶", "6").Replace("۷", "7").Replace("۸", "8").Replace("۹", "9");
        }

        public static string GetPersianNumber(string englishNumber)
        {

            return englishNumber.Replace("0", "۰").Replace( "1", "۱").Replace( "2","۲").Replace( "3", "۳").Replace("4", "۴").Replace("5", "۵").Replace("6", "۶").Replace( "7", "۷").Replace( "8", "۸").Replace( "9", "۹");
        }

        public static bool IsNumeric(string input)
        {
            double dtest;
            return double.TryParse(input, out dtest);
        }

       public static string CommaSeperator(string digit)
        {
            try
            {
                string val = "";
                double doubleDigit = 0;

                if (Double.TryParse(digit, out doubleDigit))
                {
                    bool is_long = unchecked(doubleDigit == (long)doubleDigit);
                    if (is_long)
                    {
                        val = (String.Format("{0:n0}", (long)doubleDigit));
                    }
                    else
                    {
                        val = (String.Format("{0:n0}", doubleDigit));
                    }
                }

                return val;
            }
            catch(Exception ex)
            {
                return ex.ToString();
            }

            
           
        }

        
        public static string TimeAgo(DateTime dt, int lang=1)
        {
            TimeSpan span = DateTime.Now - dt;
            if (span.Days > 365)
            {
                int years = (span.Days / 365);
                if (span.Days % 365 != 0)
                    years += 1;

                if (lang==1)
               return String.Format("حدود {0} {1} پیش",
                years, years == 1 ? "سال" : "سال");
                else
                return String.Format("about {0} {1} ago",
                years, years == 1 ? "year" : "years");
            }
            if (span.Days > 30)
            {
                int months = (span.Days / 30);
                if (span.Days % 31 != 0)
                    months += 1;
                if (lang == 1)
                    return String.Format("حدود {0} {1} پیش",
                 months, months == 1 ? "ماه" : "ماه");
                else
                return String.Format("about {0} {1} ago",
                months, months == 1 ? "month" : "months");
            }
            if (span.Days > 0)
                if (lang == 1)
                    return String.Format("حدود {0} {1} پیش",
                span.Days, span.Days == 1 ? "روز" : "روز");
            else
            return String.Format("about {0} {1} ago",
                span.Days, span.Days == 1 ? "day" : "days");
            if (span.Hours > 0)
                if (lang == 1)
                    return String.Format("حدود {0} {1} پیش",
                span.Hours, span.Hours == 1 ? "ساعت" : "ساعت");
            else
                    return String.Format("about {0} {1} ago",
               span.Hours, span.Hours == 1 ? "hour" : "hours");


            if (span.Minutes > 0)
                if (lang == 1)
                    return String.Format("حدود {0} {1} پیش",
                span.Minutes, span.Minutes == 1 ? "دقیقه" : "دقیقه");
            else
            return String.Format("about {0} {1} ago",
                span.Minutes, span.Minutes == 1 ? "minute" : "minutes");
            if (span.Seconds > 5)
                if (lang == 1)
                    return String.Format("حدود {0} ثانیه پیش", span.Seconds);
                else
                    return String.Format("about {0} seconds ago", span.Seconds);
            if (span.Seconds <= 5)
                if (lang == 1)
                    return "هم اینک";
            else
            return "just now";
            return string.Empty;
        }


       


    }

   
}