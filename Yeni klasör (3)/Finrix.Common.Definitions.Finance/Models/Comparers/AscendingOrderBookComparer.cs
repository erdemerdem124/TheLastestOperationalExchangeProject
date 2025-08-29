using System.Collections.Generic;

namespace Finrix.Common.Definitions.Finance.Comparers
{
    public class AscendingOrderBookComparer : IComparer<decimal>
    {
        public int Compare(decimal x, decimal y)
        {
            return x.CompareTo(y);
        }
    }
}