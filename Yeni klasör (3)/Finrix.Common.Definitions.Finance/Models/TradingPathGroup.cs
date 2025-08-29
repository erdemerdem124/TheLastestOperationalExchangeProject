using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using Finrix.Common.Definitions.Finance.Enums;
using UMS.Common.Base.Abstract;

namespace Finrix.Common.Definitions.Finance
{
    public class TradingPathGroup : IEntity
    {
        public TradingPathGroup(string uniqueInputString)
        {
            UniqueInputString = uniqueInputString;
        }

        public TradingPathGroup()
        {
        }
        private int? _hash = null;
        public int Id { get; set; }
        public string? NotionPageId { get; set; }
        public string UniqueInputString { get; set; }
        public DateTime DateAdded { get; set; }

        //public ArbitrageOperationalType Type { get; set; }
        [Column(TypeName = "varchar(64)")]
        public ArbitrageOperationType? ArbitrageOperationType { get; set; }
        public long? OrderNumber { get; set; }
        public bool? NeedsManualClearing { get; set; } = false;
        public bool? NeedsUnwindClearing { get; set; } = false;
        public string? CssClass { get; set; }
        public string? UserFriendlyString { get; set; }
        public Asset? ProfitCurrency { get; set; }
        public long? ProfitCurrencyId { get; set; }
        public Asset? StartingAsset { get; set; }
        public long? StartingAssetId { get; set; }
        public Asset? FinishingAsset { get; set; }
        public long? FinishingAssetId { get; set; }
        public string? IntermediaryAssetsCommaSeparated { get; set; }
        [Column(TypeName = "varchar(64)")]
        public ReturnCalculationMethod? ReturnCalculationMethod { get; set; }

        public Exchange? Exchange1 { get; set; }
        public long? Exchange1Id { get; set; }
        public Exchange? Exchange2 { get; set; }
        public long? Exchange2Id { get; set; }
        public Exchange? Exchange3 { get; set; }
        public long? Exchange3Id { get; set; }
        public Exchange? Exchange4 { get; set; }
        public long? Exchange4Id { get; set; }
        public Exchange? Exchange5 { get; set; }
        public long? Exchange5Id { get; set; }
        public Exchange? Exchange6 { get; set; }
        public long? Exchange6Id { get; set; }

        [NotMapped]
        public virtual ICollection<TradingPathGroup> CanBeClearedVia { get; set; } = new List<TradingPathGroup>();
        [NotMapped]
        public virtual ICollection<TradingPathGroup> CanClear { get; set; } = new List<TradingPathGroup>();

        public bool IsActive { get; set; } = true;
        public bool ToBeSeen { get; set; } = true;
        public bool IsSerial { get; set; } = true;
        public int ParallelityCount { get; set; } = 1;
        public int RobotNumber { get; set; } = 1;

        public decimal OrderThreshold { get; set; }
        public decimal MaxOrderAmountUSD { get; set; }
        public decimal MinOrderAmountUSD { get; set; }
        public decimal MoneyLimitUSD { get; set; }
        public decimal MoneyLimitTry { get; set; } = 0; 
        //public decimal RemainingMoneyLimitTry { get; set; } 
        public decimal MaxOrderbookTimeDifferenceMs { get; set; } /*= Utilities.Parsing.Parsing.SqlSafeMaxDecimalValue;*/
        public decimal InterArbitrageDelayMs { get; set; }
        public decimal OrderDelayMs { get; set; }
        public decimal OpportunityLifeSpanThresholdMs { get; set; }
        public decimal SlippageProtectionPercentage { get; set; }
        public int MaxConcurrentArbitrage { get; set; } = 3;
        public decimal OpportunityDumpThresholdPercentage { get; set; }
        public decimal TrackThreshold { get; set; }
        
        [NotMapped]
        public string ExchangesString
            {
                get
                {
                    return String.Join(", ", new List<Exchange?> { Exchange1, Exchange2, Exchange3, Exchange4, Exchange5, Exchange6 }.Where(e => e != null));
                }
            }
        
        [NotMapped]
        public List<Exchange?> Exchanges
            {
                get
                {
                    return new List<Exchange?> { Exchange1, Exchange2, Exchange3, Exchange4, Exchange5, Exchange6 }.Where(e => e != null).ToList();
                }
            }

        public override bool Equals(object? obj)
        {
            var tradingPathGroup = obj as TradingPathGroup;

            if (tradingPathGroup is null)
                return false;

            return this.UniqueInputString == tradingPathGroup.UniqueInputString;
        }

        protected bool Equals(TradingPathGroup other)
        {
            return UniqueInputString == other.UniqueInputString;
        }
        public override int GetHashCode()
        {
            return this.GetHash().Value;
        }
        public int? GetHash()
        {
            if(_hash == null)
            {
                _hash = UniqueInputString != null ? UniqueInputString.GetHashCode() : null;
            }
            return _hash; 
        }

        public override string ToString()
        {
            return this.UniqueInputString;
        }

        //public decimal MaxAllowedPortfolioRatio { get; set; 
    }
}
