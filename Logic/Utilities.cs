using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Security.Cryptography;
using System.Threading.Tasks;
using DinkToPdf;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

// For more information on enabling MVC for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace CCLUB.API.Logic
{
    public static class Utilities
    {
        public static double GetRandomNumber(double minimum, double maximum)
        {
            Random random = new Random();
            return random.NextDouble() * (maximum - minimum) + minimum;
        }

        public static string CommaSeperator(BigInteger digit)
        {
            return string.Format("{0:n0}", digit);
        }

        public static bool ByteArrayToFile(string fileName, byte[] byteArray)
        {
            try
            {
                using (var fs = new FileStream(fileName, FileMode.Create, FileAccess.Write))
                {
                    fs.Write(byteArray, 0, byteArray.Length);
                    return true;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception caught in process: {0}", ex);
                return false;
            }
        }

     
            public static string KiloFormat(this Int64 num)
            {
                if (num >= 100000000)
                    return (num / 1000000).ToString("#,0م");

                if (num >= 10000000)
                    return (num / 1000000).ToString("0.#") + "م";

                if (num >= 100000)
                    return (num / 1000).ToString("#,0هزار");

                if (num >= 10000)
                    return (num / 1000).ToString("0.#") + "هزار";

                return num.ToString("#,0");
            }
        }


   
}
