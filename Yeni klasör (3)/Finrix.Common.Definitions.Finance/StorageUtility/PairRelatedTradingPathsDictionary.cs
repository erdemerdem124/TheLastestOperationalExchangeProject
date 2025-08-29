using Finrix.Common.Definitions.Finance.Enums;
using System.Collections.Generic;

namespace Finrix.Common.Definitions.Finance.StorageUtility
{
    public interface PairRelatedTradingPathsDictionary : IDictionary<Pair, IDictionary<PriceType, List<TradingPath>>>
    {
    }
}
