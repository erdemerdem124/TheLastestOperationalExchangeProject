using UMS.Common.Utilities.Utility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UMS.Common.Utilities.Helpers
{
    public static class TimestampHelper
    {

        public static DateTime UnixTimeStampToDateTime(double unixTimeStamp)
        {
            // Unix timestamp is seconds past epoch
            DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
            dateTime = dateTime.AddMilliseconds(unixTimeStamp).ToLocalTime();
            return dateTime;
        }

        public static long HoursToMilliseconds(int hours)
        {
            return hours * 3600000;
        }

        public static long DateToMillisecondsTimestamp(this DateTime date)
        {
            return ((DateTimeOffset)date).ToUnixTimeMilliseconds();
        }
        public static long DateToMicrosecondsTimestamp(this DateTime date)
        {
            var num = date.Ticks / 10;
            return num - 62135596800000000L;
        }

        public static long SingaporeTimeToUtcTimestamp(long timestamp)
        {
            // Singapore time is GMT+8
            // We have to subtract 8 hours

            long toSubtract = HoursToMilliseconds(8);

            return timestamp - toSubtract;
        }

        public static long CurrentUtcMillisecondTimestamp()
        {
            DateTime utc = Parsing.DbSafeUtcDateTimeNow;

            return utc.DateToMillisecondsTimestamp();
        }

        public static long SecondsToMillisecondsTimestamp(long seconds)
        {
            return seconds * 1000;
        }
        public static long ToUnixTimeMilliseconds(this DateTime date)
        {
            var epoch = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            return Convert.ToInt64((date - epoch).TotalMilliseconds);
        }

        public static long ToUnixTimeSeconds(this DateTime date)
        {
            var epoch = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            return Convert.ToInt64((date - epoch).TotalSeconds);
        }
    }
}
