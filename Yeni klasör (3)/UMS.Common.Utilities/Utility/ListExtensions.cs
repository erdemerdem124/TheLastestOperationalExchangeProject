using System;
using System.Collections.Generic;

namespace UMS.Common.Utilities.Utility
{
    static class ListExtensions
    {
        public static T Find<T>(this List<T> @this, Func<T, bool> predicate)
        {
            for (int i = 0; i < @this.Count; i++)
                if (predicate(@this[i]))
                    return @this[i];

            return default;
        }
    }
}
