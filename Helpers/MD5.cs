using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace CCLUB.API.Helpers
{
    public class MD5
    {
        private static TripleDESCryptoServiceProvider DES = new TripleDESCryptoServiceProvider();

        private static MD5CryptoServiceProvider MD5CSP = new MD5CryptoServiceProvider();

        public static byte[] MD5Hash(string value)
        {
            return MD5CSP.ComputeHash(Encoding.Unicode.GetBytes(value));
        }

        public static string Encrypt(string stringToEncrypt, string key)
        {
            DES.Key = MD5Hash(key);
            DES.Mode = CipherMode.ECB;
            byte[] bytes = Encoding.Unicode.GetBytes(stringToEncrypt);
            return Convert.ToBase64String(DES.CreateEncryptor().TransformFinalBlock(bytes, 0, bytes.Length));
        }

        public static string Decrypt(string encryptedString, string key)
        {
            try
            {
                DES.Key = MD5Hash(key);
                DES.Mode = CipherMode.ECB;
                byte[] array = Convert.FromBase64String(encryptedString);
                return Encoding.Unicode.GetString(DES.CreateDecryptor().TransformFinalBlock(array, 0, array.Length));
            }
            catch (Exception)
            {
                throw new Exception("Invalid Key - Decryption Failed");
            }
        }

        public static byte[] StringToByteArray(string hex)
        {
            return Enumerable.Range(0, hex.Length)
                             .Where(x => x % 2 == 0)
                             .Select(x => Convert.ToByte(hex.Substring(x, 2), 16))
                             .ToArray();
        }

    }
}
