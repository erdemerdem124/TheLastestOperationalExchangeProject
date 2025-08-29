using System;
using System.Collections.Generic;
using System.Text;

namespace UMS.Common.Utilities.Helpers
{
    public static class StringHelper
    {

        public static string Left(this string s, int len) =>
    string.IsNullOrEmpty(s) ? s : s.Substring(0, Math.Min(len, s.Length));

        public static string Right(this string s, int len) =>
            string.IsNullOrEmpty(s) ? s
              : s.Substring(Math.Max(0, s.Length - len));

        public static string Escape(this string val)
        {
            return val.Replace("&", "&amp;").Replace("\"", "&quot;").Replace("'", "&apos;").Replace(">", "&gt;").Replace("<", "&lt;");

        }

        // Helper method to pluralize a table name (very simple implementation)
        public static string Pluralize(this string name)
        {

            if (string.IsNullOrEmpty(name))
            {
                return name;
            }

            string result;
            if (name.EndsWith("y"))
            {
                result = name.Substring(0, name.Length - 1) + "ies";
            }
            else if (name.EndsWith("s") || name.EndsWith("x") || name.EndsWith("z") ||
                name.EndsWith("ch") || name.EndsWith("sh"))
            {
                result = name + "es";
            }
            else
            {
                result = name + "s";
            }

            return result;
        }
    }
}
