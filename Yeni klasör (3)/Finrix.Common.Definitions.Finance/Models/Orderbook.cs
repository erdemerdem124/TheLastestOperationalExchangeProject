using Finrix.Common.Definitions.Finance.Comparers;
using System;
using System.Collections.Generic;
using System.Linq;
using UMS.Common.Base.Abstract;

namespace Finrix.Common.Definitions.Finance
{
    public class Orderbook : IEntity
    {
        public int Id { get; set; }
        public string? NotionPageId { get; set; }

        private static IComparer<decimal> _descending = new DescendingOrderBookComparer();
        private static IComparer<decimal> _ascending = new AscendingOrderBookComparer();

        public long TimeStamp { get; set; }
        /// <summary>
        /// Price => Size dictionary
        /// required
        /// </summary>
    
        public SortedDictionary<decimal, decimal> Asks { get; set; }
        /// <summary>
        /// Price => Size dictionary
        /// required
        /// </summary>
        public SortedDictionary<decimal, decimal> Bids { get; set; }
        public Pair Pair { get; }
        public Exchange Exchange { get; }
        public bool IsUpdateData { get; set; } = false;


        public decimal AskChange { get; set; }
        public decimal BidChange { get; set; }
        public decimal MidChange { get; set; }

        //public Quote BestAsk => new Quote()
        //{
        //    Price = (decimal) this.Asks.FirstOrDefault().Key,
        //    Size = (decimal) this.Asks.FirstOrDefault().Value,
        //};

        //public Quote BestBid => new Quote()
        //{
        //    Price = (decimal) this.Bids.FirstOrDefault().Key,
        //    Size = (decimal) this.Bids.FirstOrDefault().Value,
        //};

        public decimal BestAskPrice => this.Asks.FirstOrDefault().Key;
        public decimal BestAskSize => this.Asks.FirstOrDefault().Value;
        public decimal BestBidPrice => this.Bids.FirstOrDefault().Key;
        public decimal BestBidSize => this.Bids.FirstOrDefault().Value;

        public DateTime DateAdded { get; set; }
        public Orderbook(Pair pair)
        {
            this.Pair = pair;
            this.Exchange = pair.Exchange;
            this.Asks = new SortedDictionary<decimal, decimal>(_ascending);
            this.Bids = new SortedDictionary<decimal, decimal>(_descending);
            this.TimeStamp = (long)DateTime.UtcNow.ToUniversalTime().Subtract(
    new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc)
    ).TotalMilliseconds;
        }

        public override string ToString()
        {
            return $"{TimeStamp} {Pair} Ask:{Asks.Count}, Bid:{Bids.Count}, BestAsk: {this.Asks.FirstOrDefault().Key}, BestAskSize: {this.Asks.FirstOrDefault().Value}, BestBid: {this.Bids.FirstOrDefault().Key}, BestBidSize: {this.Bids.FirstOrDefault().Value}";
        }

        public int? GetHash()
        {
            if (Pair?.FriendlyName == null) return null;
            return (this.Pair.FriendlyName + this.TimeStamp.ToString()).GetHashCode();
        }
    }
}
