using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace UMS.Common.Utilities.Utility
{
    //comment test
    public static class Parsing
    {
        public static readonly decimal SqlSafeMaxDecimalValue = 99999999;
        private static readonly CultureInfo Tr = new CultureInfo("tr-TR");

        //public static decimal ParseDecimal(string text)
        //{
        //    if (text.Contains(","))
        //        return decimal.Parse(text, Tr);

        //    return decimal.Parse(text,  NumberStyles.AllowExponent | NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture);
        //}
        public static unsafe decimal ParseDecimal(string s)
        {
           // if (s == null) return 0;

            if (s.Contains(","))
                return decimal.Parse(s, Tr);

            return decimal.Parse(s, NumberStyles.AllowExponent | NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture);

            //int index = 0;
            //int startpos = 0;

            //fixed (char* pStringBuffer = s)
            //{
            //    for (int n = 0; n < s.Length; n++)
            //    {
            //        if (s[n] == ' ' || n == s.Length - 1)
            //        {
            //            if (n == s.Length - 1)
            //                n++;

            //            return _ParseDecimal((pStringBuffer + startpos), n - startpos); // int.Parse(new string(pStringBuffer, startpos, n - startpos));
            //        }
            //    }
            //}

            //return 0;
        }

        public static string TrimTrailingZeroes(string str)
        {
            if(str.Contains('.') || str.Contains(','))
            {
                return str.TrimEnd('0').TrimEnd('.');
            }
            else return str;
        }

        private static unsafe decimal _ParseDecimal(char* input, int len)
        {
            //float ret = 0f;      // return value
            int pos = 0;           // read pointer position
            int part = 0;          // the current part (int, float and sci parts of the number)
            bool neg = false;      // true if part is a negative number

            decimal* ret = stackalloc decimal[1];

            // find start
            while (pos < len && (input[pos] < '0' || input[pos] > '9') && input[pos] != '-' && input[pos] != '.')
                pos++;

            // sign
            if (input[pos] == '-')
            {
                neg = true;
                pos++;
            }

            // integer part
            while (pos < len && !(input[pos] > '9' || input[pos] < '0'))
                part = part * 10 + (input[pos++] - '0');

            *ret = neg ? (part * -1) : part;

            // float part
            if (pos < len && input[pos] == '.')
            {
                pos++;
                double mul = 1;
                part = 0;

                while (pos < len && !(input[pos] > '9' || input[pos] < '0'))
                {
                    part = part * 10 + (input[pos] - '0');
                    mul *= 10;
                    pos++;
                }

                if (neg)
                    *ret -= (decimal)part / (decimal)mul;
                else
                    *ret += (decimal)part / (decimal)mul;

            }

            // scientific part
            if (pos < len && (input[pos] == 'e' || input[pos] == 'E'))
            {
                pos++;
                neg = (input[pos] == '-'); pos++;
                part = 0;
                while (pos < len && !(input[pos] > '9' || input[pos] < '0'))
                {
                    part = part * 10 + (input[pos++] - '0');
                }

                if (neg)
                    *ret /= (decimal)Math.Pow(10d, (double)part);
                else
                    *ret *= (decimal)Math.Pow(10d, (double)part);
            }

            return *ret;
        }

        public static decimal CeilingDecimalByMultiplier(decimal val, decimal multiplier)
        {
            return (((int)(val/multiplier))+1)*multiplier;
        }
        public static decimal FloorDecimalByMultiplier(decimal val, decimal multiplier)
        {
            return ((int)(val/multiplier))*multiplier;
        }
        public static decimal FloorDecimal(decimal val, int digit)
        {
            return Math.Round(val - (decimal)(4.999999999 * Math.Pow(10, -1 * (digit + 1))), digit);
        }

        public static decimal CeilingDecimal(decimal val, int digit)
        {
            return Math.Round(val + (decimal)(4.999999999 * Math.Pow(10, -1 * (digit + 1))), digit);
        }

        public static double RoundToSignificantDigits(this double d, int digits)
        {
            if (d == 0)
                return 0;

            double scale = Math.Pow(10, Math.Floor(Math.Log10(Math.Abs(d))) + 1);
            return scale * Math.Round(d / scale, digits);
        }

        public static decimal FloorToSignificantDigits(this decimal d, int digits)
        {
            if (d == 0)
                return 0;

            decimal scale = (decimal)Math.Pow(10, Math.Floor(Math.Log10((double)Math.Abs(d))) + 1);
            return scale * FloorDecimal(d / scale, digits);
        }

        public static decimal CeilingToSignificantDigits(this decimal d, int digits)
        {
            if (d == 0)
                return 0;

            decimal scale = (decimal)Math.Pow(10, Math.Floor(Math.Log10((double)Math.Abs(d))) + 1);
            return scale * CeilingDecimal(d / scale, digits);
        }


        public static DateTime UnixTimeStampToDateTime(this long unixTimeStamp, bool isMilliseconds = true)
        {
            var dtDateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, System.DateTimeKind.Utc);
            
            dtDateTime = !isMilliseconds 
                ? dtDateTime.AddSeconds(unixTimeStamp).ToLocalTime() 
                : dtDateTime.AddMilliseconds(unixTimeStamp).ToLocalTime();

            return dtDateTime;
        }

        public static NumberFormatInfo nfi2 = new NumberFormatInfo() { NumberDecimalSeparator = ",", NumberDecimalDigits = 2, NumberGroupSeparator = ".", NumberGroupSizes = new int[] { 3 } };
        public static NumberFormatInfo nfi3 = new NumberFormatInfo() { NumberDecimalSeparator = ",", NumberDecimalDigits = 3, NumberGroupSeparator = ".", NumberGroupSizes = new int[] { 3 } };
        public static NumberFormatInfo nfi1 = new NumberFormatInfo() { NumberDecimalSeparator = ",", NumberDecimalDigits = 1, NumberGroupSeparator = ".", NumberGroupSizes = new int[] { 3 } };
        public static NumberFormatInfo nfi0 = new NumberFormatInfo() { NumberDecimalSeparator = ",", NumberDecimalDigits = 0, NumberGroupSeparator = ".", NumberGroupSizes = new int[] { 3 } };
        public static NumberFormatInfo nfi4 = new NumberFormatInfo() { NumberDecimalSeparator = ",", NumberDecimalDigits = 4, NumberGroupSeparator = ".", NumberGroupSizes = new int[] { 3 } };                                                         
        public static NumberFormatInfo nfi8 = new NumberFormatInfo() { NumberDecimalSeparator = ",", NumberDecimalDigits = 8, NumberGroupSeparator = ".", NumberGroupSizes = new int[] { 3 } };
        
        public static string ToStringByValue(this decimal val)
        {
            return val < 1000 
                ? val.ToString("N", nfi3) 
                : val.ToString("N", val < 10000 ? nfi2 : nfi1);
        }
        
        public static string ToStringRemovingTrailingZeros(this decimal val)
        {
            return val.ToString("N", nfi8).TrimEnd('0').TrimEnd(',');
        }


        public static DateTime DbSafeUtcDateTimeNow 
        {
            get
            {
                var now = DateTime.UtcNow;
                return new DateTime(now.Ticks - now.Ticks % TimeSpan.TicksPerMillisecond, now.Kind);
            }
        }

    }
    public static class EnumUtils
    {
        public static IEnumerable<T> GetValues<T>()
        {
            return Enum.GetValues(typeof(T)).Cast<T>();
        }
    }
}

