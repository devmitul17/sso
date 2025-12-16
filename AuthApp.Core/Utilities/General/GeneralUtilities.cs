using AuthApp.Core.Consts;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.IO;
using System.Reflection;
using System.Text;

namespace AuthApp.Core.Utilities.General
{
    /// <summary>
    /// General Utilities
    /// </summary>
    public class GeneralUtilities : IGeneralUtilities
    {
        /// <summary>
        /// Get ordinal number
        /// </summary>
        /// <param name="num"></param>
        /// <returns></returns>
        public string GetOrdinalNumber(int num)
        {
            if (num <= 0) return num.ToString();

            switch (num % 100)
            {
                case 11:
                case 12:
                case 13:
                    return num + "th";
            }

            switch (num % 10)
            {
                case 1:
                    return num + "st";
                case 2:
                    return num + "nd";
                case 3:
                    return num + "rd";
                default:
                    return num + "th";
            }
        }
        /// <summary>
        /// Get role priority
        /// </summary>
        /// <param name="role"></param>
        /// <returns></returns>
        public int GetRolePriority(RoleTypes? role)
        {
            switch (role)
            {
                case RoleTypes.SuperAdmin:
                    return (int)RoleTypePriority.SuperAdmin;
                case RoleTypes.Guest:
                    return (int)RoleTypePriority.Guest;
                default:
                    return 0;
            }
        }
        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="list"></param>
        /// <returns></returns>
        public byte[] CreateCSV<T>(IEnumerable<T> list)
        {
            var stream = new MemoryStream();
            using (var sw = new StreamWriter(stream))
            {
                CreateRows(list, sw);
                sw.Flush();
                stream.Position = 0;
            }

            return stream.ToArray();
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="doubleNumber"></param>
        /// <returns></returns>
        public string NumberToWords(double doubleNumber)
        {
            var beforeFloatingPoint = (int)Math.Floor(doubleNumber);
            var beforeFloatingPointWord = $"{NumberToWords(beforeFloatingPoint)} Rupee";
            var afterFloatingPointWord = $"{SmallNumberToWord((int)((doubleNumber - beforeFloatingPoint) * 100), "")} paisa";
            return $"{beforeFloatingPointWord} and {afterFloatingPointWord}";
        }
        /// <summary>
        /// Decode JWT
        /// </summary>
        /// <param name="tokenString"></param>
        /// <returns></returns>
        public JwtSecurityToken DecodeJWT(string tokenString)
        {
            // Trim 'Bearer ' from the start since its just a prefix for the token
            var jwtEncodedString = tokenString.Replace("Bearer ", "");

            // Instantiate a new Jwt Security Token from the Jwt Encoded String
            var handler = new JwtSecurityTokenHandler();
            var token = handler.ReadJwtToken(tokenString);

            return token;
        }
        /// <summary>
        /// Unix TimeStamp To DateTime
        /// </summary>
        /// <param name="unixTimeStamp"></param>
        /// <returns></returns>
        public DateTime UnixTimeStampToDateTime(double unixTimeStamp)
        {
            // Unix timestamp is seconds past epoch
            DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
            dateTime = dateTime.AddSeconds(unixTimeStamp).ToLocalTime();
            return dateTime;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="list"></param>
        /// <param name="sw"></param>
        private void CreateRows<T>(IEnumerable<T> list, StreamWriter sw)
        {
            foreach (var item in list)
            {
                PropertyInfo[] properties = typeof(T).GetProperties();
                for (int i = 0; i < properties.Length - 1; i++)
                {
                    var prop = properties[i];
                    sw.Write(prop.GetValue(item) + ",");
                }
                var lastProp = properties[properties.Length - 1];
                sw.Write(lastProp.GetValue(item) + sw.NewLine);
            }
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="number"></param>
        /// <returns></returns>
        private string NumberToWords(int number)
        {
            if (number == 0)
                return "zero";

            if (number < 0)
                return "minus " + NumberToWords(Math.Abs(number));

            var words = "";

            if (number / 1000000000 > 0)
            {
                words += NumberToWords(number / 1000000000) + " billion ";
                number %= 1000000000;
            }

            if (number / 1000000 > 0)
            {
                words += NumberToWords(number / 1000000) + " million ";
                number %= 1000000;
            }

            if (number / 1000 > 0)
            {
                words += NumberToWords(number / 1000) + " thousand ";
                number %= 1000;
            }

            if (number / 100 > 0)
            {
                words += NumberToWords(number / 100) + " hundred ";
                number %= 100;
            }

            words = SmallNumberToWord(number, words);

            return words;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="number"></param>
        /// <param name="words"></param>
        /// <returns></returns>
        private string SmallNumberToWord(int number, string words)
        {
            if (number <= 0) return words;
            if (words != "")
                words += " ";

            var unitsMap = new[] { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine", "ten", "eleven", "twelve", "thirteen", "fourteen", "fifteen", "sixteen", "seventeen", "eighteen", "nineteen" };
            var tensMap = new[] { "zero", "ten", "twenty", "thirty", "forty", "fifty", "sixty", "seventy", "eighty", "ninety" };

            if (number < 20)
                words += unitsMap[number];
            else
            {
                words += tensMap[number / 10];
                if ((number % 10) > 0)
                    words += "-" + unitsMap[number % 10];
            }
            return words;
        }
        /// <summary>
        /// Random string generaterator
        /// </summary>
        /// <param name="length"></param>
        /// <returns></returns>
        public string GenerateRandomString(int length)
        {
            return SecureStringGenerator.Generate(length);
        }
    }
}
