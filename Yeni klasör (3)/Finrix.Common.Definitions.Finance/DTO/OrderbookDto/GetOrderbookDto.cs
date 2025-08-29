using Finrix.Common.Definitions.Finance.DTO.ExchangeDto;
using Finrix.Common.Definitions.Finance.DTO.PairDto;
using System.Collections.Generic;
using UMS.Common.Base.Abstract;

namespace Finrix.Common.Definitions.Finance.DTO.OrderbookDto
{
    public class GetOrderbookDto : IDto
    {
        public int TimeStamp { get; set; }
        public SortedDictionary<decimal, decimal> Asks { get; set; }
        public SortedDictionary<decimal, decimal> Bids { get; set; }
        public GetPairDto Pair { get; }
        public GetExchangeDto Exchange { get; }
        public bool IsUpdateData { get; set; } = false;


        public decimal AskChange { get; set; }
        public decimal BidChange { get; set; }
        public decimal MidChange { get; set; }

        //public Quote BestAsk { get; set; }

        //public Quote BestBid { get; set; }
    }
}
