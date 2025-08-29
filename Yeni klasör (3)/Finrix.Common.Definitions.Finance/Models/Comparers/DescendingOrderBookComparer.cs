using System.Collections.Generic;

namespace Finrix.Common.Definitions.Finance.Comparers
{
    public class DescendingOrderBookComparer : IComparer<decimal>
    {
        public int Compare(decimal x, decimal y)
        {
            return y.CompareTo(x);
        }
    }
}
