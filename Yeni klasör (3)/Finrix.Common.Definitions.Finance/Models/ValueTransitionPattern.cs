using System.Collections.Generic;
using System.Linq;

namespace Finrix.Common.Definitions.Finance
{
    public class ValueTransitionPattern
    {
        public List<List<TradeAction>> TradingChains { get; set; } = new List<List<TradeAction>>();

        public List<TradeAction> AllActions => TradingChains.SelectMany(chain => chain).ToList();
        public int TotalTransitionCount => TradingChains.SelectMany(c => c).Count();
        public int ParallelTransitionCount => TradingChains.Count();
        public List<List<TradeAction>> IncompleteTradingChains => TradingChains
            .Where(c =>
            c.Count < 2 || (
                c != null && c.Count() > 1 &&
                c.FirstOrDefault().StartingAsset.Name == c.LastOrDefault().FinishingAsset.Name &&
                c.FirstOrDefault().StartingExchange.Name == c.LastOrDefault().FinishingExchange.Name))
            .ToList();
        public List<List<TradeAction>> IncompleteTradingChainsTrio => TradingChains
            .Where(c =>
            c.Count < 3 || (
                c != null && c.Count() > 1 &&
                c.FirstOrDefault().StartingAsset.Name == c.LastOrDefault().FinishingAsset.Name &&
                c.FirstOrDefault().StartingExchange.Name == c.LastOrDefault().FinishingExchange.Name))
            .ToList();

    }
}
