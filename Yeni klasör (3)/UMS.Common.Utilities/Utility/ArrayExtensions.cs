using System;

namespace UMS.Common.Utilities.Utility
{
    static class ArrayExtensions
    {
        public static T Find<T>(this T[] @this, Func<T, bool> predicate)
        {
            foreach (var elem in @this)
                if (predicate(elem))
                    return elem;

            return default;
        }
    }
}
