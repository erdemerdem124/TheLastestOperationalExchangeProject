using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using UMS.Common.Base.Abstract;

namespace Finrix.Common.Definitions.Finance
{
    public class Arbitrage : IEntity
    {
        public int Id { get; set; }
        public string? NotionPageId { get; set; }
        public string? FriendlyId { get; set; }
        public string? Description { get; set; }
        public string? ProfitCurrency { get; set; }
        public DateTime DateExecuted { get; set; }
        public double? TotalDurationUs { get; set; }
        public double? MarketRiskDurationUs { get; set; }
        public virtual ICollection<Order> Orders { get; set; } = new HashSet<Order>();
        public virtual Capital Capital { get; set; }
        public virtual TradingPath TradingPath { get; set; }
        [NotMapped]
        public virtual ArbitrageOpportunity TriggeringOpportunity { get; set; }
        //public decimal ExpectedReturn { get; set; }
        public decimal ExpectedReturnRatio { get; set; }
        public decimal RealizedReturn { get; set; }
        public decimal RealizedReturnRatio { get; set; }
        public bool IsDemo { get; set; } = false;
        public bool ManuallyHandled { get; set; } = false;
        public bool IsFinalized { get; set; } = false;
        public bool IsSuccesful { get; set; }


        public decimal? TargetPrice1 { get; set; }
        public decimal? TargetPrice2 { get; set; }
        public decimal? TargetPrice3 { get; set; }
        public decimal? TargetPrice4 { get; set; }
        public decimal? TargetPrice5 { get; set; }
        public decimal? TargetPrice6 { get; set; }

        public DateTime DateAdded { get; set; }

        public int TotalReturnDropCount { get
            {
                return this.Orders.Sum(o => o?.ReturnDropCount ?? 0);
            }
        }


        private List<Order> orderedOrders { get; set; } = null;
        [NotMapped]
        public List<Order> OrderedOrders
        {
            get
            {
                if (orderedOrders != null && orderedOrders.Count == Orders.Count)
                {
                    return orderedOrders;
                }
                else
                {
                    orderedOrders = this.Orders.OrderBy(s => s.Id).ToList();
                    return orderedOrders;
                }
            }
        }


        //public virtual Report OwnerReport {get; set;}
        //[NotMapped]
        //public Order FirstOrder => this.OrderedOrders[0];
        //[NotMapped]
        //public Order SecondOrder => this.OrderedOrders[1];
        //[NotMapped]
        //public Order ThirdOrder => this.OrderedOrders[2];
        //[NotMapped]
        //public Order LastOrder => this.OrderedOrders.LastOrDefault();

#nullable enable
        [NotMapped]
        public Order? FirstOrder => this.OrderedOrders.Count == 0 ? null : this.OrderedOrders[0];
        [NotMapped]
        public Order? SecondOrder => this.OrderedOrders.Count > 1 ? this.OrderedOrders[1] : null;
        [NotMapped]
        public Order? ThirdOrder => this.OrderedOrders.Count > 2 ? this.OrderedOrders[2] : null;
        [NotMapped]
        public Order? LastOrder => this.OrderedOrders.LastOrDefault();
#nullable disable

        public int? GetHash()
        {
            return FriendlyId != null ? FriendlyId.GetHashCode() : null;
        }
        //public List<Capital> GetProfits()
        //{
        //    var GivenCapitals = this.Orders.Select(o => o.GetStartingAmount()).ToList();
        //    GivenCapitals.ForEach(gc => gc.Amount *= -1);

        //    var TakenCapitals = this.Orders.Select(o => 
        //    {
        //        var res = o.GetFinishedAmount();

        //        //var TradingFee = o.Direction == Direction.Buy ?
        //        //    (o.Pair.TradingFeeTakenFromBoughtAmount ? 0 : o.Pair.GetTakerFee()) :
        //        //    (o.Pair.TradingFeeTakenFromSoldAmount ? 0 : o.Pair.GetTakerFee());

        //        //res.Amount *= (1 - TradingFee);

        //        return res; 
        //    }).ToList();

        //    var AllCapitals = TakenCapitals.Union(GivenCapitals).ToList();

        //    return AllCapitals
        //        .GroupBy(c => c.Currency)
        //        .Select(g => 
        //            new Capital(g.Key, g.Sum(c => c.Amount)))
        //        .Where(c => c.Amount != 0)
        //        .ToList();
        //}

        ////TODO Use it in arbitragerobot to calculate realized return and mapper should use the property
        //public Capital GetAggregatedProfit(Asset TargetCurrency)
        //{
        //    var profits = this.GetProfits();

        //    var amount = profits.Sum(p => p.ConvertCapital(TargetCurrency).Amount);

        //    return new Capital(TargetCurrency, amount);
        //}

    }
}
