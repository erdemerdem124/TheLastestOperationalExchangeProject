using Finrix.Common.Definitions.Finance.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using UMS.Common.Base.Abstract;

namespace Finrix.Common.Definitions.Finance
{

    public class ArbitrageOpportunity : IEntity
    {
        public int Id { get; set; }
        public string? NotionPageId { get; set; }    
        public TimeSpan TimeDifference { get; set; }
        public Capital UsdVolume { get; set; }
        public Capital CoinVolume { get; set; }
        public decimal EstimatedMarketDirection { get; set; } = 0;
        public TradeAction LaggingStep { get; set; } = null;

        [Column(TypeName = "varchar(64)")]
        public virtual ArbitrageReturnCalculation ArbitrageCalculation { get; set; }
        [Column(TypeName = "varchar(64)")]
        public virtual ReturnCalculationMethod ReturnCalculation { get; set; }

        public TradingPath Path { get; set; }
        public Capital StartingVolume { get; set; }
        public List<decimal> Prices { get; set; }
        public List<decimal> LimitProfitablePrices { get; set; }
        public decimal ExpectedReturnRatio { get; set; }
        public decimal ExpectedReturn { get; set; }
        public long Timestamp { get; set; }
        public long LifeSpan { get; set; } = 0;
        public DateTime DateAdded { get; set; }
        public override string ToString()
        {
            return (this.ExpectedReturnRatio + " - " + this.TimeDifference);
        }

        public int? GetHash()
        {
            return (int?)Id;
        }

        public List<decimal> PairPriceChanges { get; set; } = new List<decimal>();
        public List<long> OrderbookTimestamps { get; set; } = new List<long>();

    }

}
